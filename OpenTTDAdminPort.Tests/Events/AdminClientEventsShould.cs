using AutoFixture;
using OpenTTDAdminPort.Events;
using OpenTTDAdminPort.Events.Creators;
using OpenTTDAdminPort.Game;
using OpenTTDAdminPort.MainActor.StateData;
using OpenTTDAdminPort.Messages;
using OpenTTDAdminPort.Tests.Cusomizations;
using Xunit;

namespace OpenTTDAdminPort.Tests.Events
{
    public class AdminClientEventsShould
    {
        private readonly DefaultFixture fixture = new();

        [Fact]
        public void ReportTheJoiningPlayerAndJoinDate_WhenClientInfoArrives()
        {
            var other = fixture.Create<Player>() with { ClientId = 1 };
            var player = fixture.Create<Player>() with { ClientId = 2 };
            var previous = fixture.Create<ConnectedData>().UpsertPlayer(other);
            var current = previous.UpsertPlayer(player);
            var message = new AdminServerClientInfoMessage
            {
                ClientId = player.ClientId,
                Hostname = player.Hostname,
                ClientName = player.Name,
                PlayingAs = player.PlayingAs,
                JoinDate = new OttdDate(15, 6, 1980),
            };
            var factory = new AdminEventFactory(new AdminClientInfoEventCreator());

            var result = Assert.IsType<AdminClientInfoEvent>(factory.Create(message, previous, current));

            Assert.Equal(AdminEventType.ClientInfo, result.EventType);
            Assert.Equal(player, result.Player);
            Assert.Equal(message.JoinDate, result.JoinDate);
        }

        [Fact]
        public void ReportTheUpdatedPlayer_WhenNameAndCompanyChange()
        {
            var other = fixture.Create<Player>() with { ClientId = 1 };
            var player = fixture.Create<Player>() with { ClientId = 2, Name = "Alice", PlayingAs = 1 };
            var previous = fixture.Create<ConnectedData>().UpsertPlayer(other).UpsertPlayer(player);
            var updated = player with { Name = "Bob", PlayingAs = 3 };
            var current = previous.UpsertPlayer(updated);
            var message = new AdminServerClientUpdateMessage(updated.ClientId, updated.Name, updated.PlayingAs);
            var factory = new AdminEventFactory(new AdminClientUpdateEventCreator());

            var result = Assert.IsType<AdminClientUpdateEvent>(factory.Create(message, previous, current));

            Assert.Equal(AdminEventType.ClientUpdate, result.EventType);
            Assert.Equal(updated, result.Player);
        }
    }
}
