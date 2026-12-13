using System.Collections.Generic;

namespace TcpServer;

public interface ProtoFilter
{
	void input(byte[] _1);

	List<string> swap_msgs();
}
