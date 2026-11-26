namespace Azur.Core.MMap;

public interface ISOData
{
	void FromSource(object sourceObj);

	void ToBytes(IMemoryWriter writer);

	void FromBytes(IMemoryReader reader);
}
