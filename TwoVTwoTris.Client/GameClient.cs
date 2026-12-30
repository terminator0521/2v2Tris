using Riptide;

namespace TwoVTwoTris.Client
{
    public class GameClient
    {
        internal Riptide.Client client { get; private set; }

        GameClient()
        {
            client = new Riptide.Client();
        }

    }
}
