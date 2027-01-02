using Riptide;

namespace TwoVTwoTris.MultiplayerClient
{
    public class GameClient
    {
        internal Client Client { get; private set; }

        GameClient()
        {
            client = new Riptide.Client();
        }

    }
}
