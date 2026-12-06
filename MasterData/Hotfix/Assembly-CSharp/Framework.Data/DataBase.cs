using System.IO;

namespace Framework.Data;

public interface DataBase
{
	void Decode(MemoryStream stream);

	int Key();
}
