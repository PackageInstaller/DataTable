using System.Collections.Generic;

namespace TcpServer;

public interface ProtoFilter
{
	void input(byte[] p1);

	List<string> swap_msgs();
}
