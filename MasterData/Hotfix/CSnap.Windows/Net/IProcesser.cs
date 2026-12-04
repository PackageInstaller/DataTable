namespace Net;

public interface IProcesser
{
	void Marshal(DoubleEndStream stream, object obj);

	object Unmarshal(DoubleEndStream stream);
}
