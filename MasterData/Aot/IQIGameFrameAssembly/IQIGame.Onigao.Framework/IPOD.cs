namespace IQIGame.Onigao.Framework;

public interface IPOD
{
	void Clear();

	void Serial(SOutputStream sout);

	void UnSerial(SInputStream sin);

	void UnSerial(byte[] bytes)
	{
		using SInputStream sInputStream = new SInputStream();
		sInputStream.Init(bytes, 0, bytes.Length);
		UnSerial(sInputStream);
	}

	byte[] Serial(int capacity = 32)
	{
		using SOutputStream sOutputStream = new SOutputStream(capacity);
		Serial(sOutputStream);
		return sOutputStream.ToByteArray();
	}
}
