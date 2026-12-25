namespace BlackJack.BJFramework.Runtime.Resource;

public class BytesScriptableObjectMD5 : BytesScripableObject
{
	public string m_MD5;

	public override void SetBytes(byte[] p1)
	{
		base.SetBytes(p1);
		m_MD5 = Util.CreateMd5FromBytes(m_bytes);
	}
}
