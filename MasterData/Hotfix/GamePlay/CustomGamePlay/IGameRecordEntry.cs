using System.IO;

namespace CustomGamePlay;

public interface IGameRecordEntry
{
	void Write(BinaryWriter binaryWriter);

	void Read(BinaryReader binaryReader);

	void Reset();
}
