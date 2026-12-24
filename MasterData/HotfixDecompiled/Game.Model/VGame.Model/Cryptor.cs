namespace VGame.Model
{
	public class Cryptor
	{
		private byte[] _key;

		public Cryptor(byte[] key)
		{
			_key = new byte[key.Length];
			Array.Copy(key, _key, key.Length);
		}

		public void Encrypt(byte[] buffer, int len)
		{
			FrameSyncEncoding.XORCodec((buffer), (10), (len - ExprUtility.Add((-201418147), (201418157))), (_key));
		}

		public void Decrypt(byte[] buffer, int len)
		{
			FrameSyncEncoding.XORCodec((buffer), (ExprUtility.Multiply((-1691519837), (0))), (len), (_key));
		}
	}
}
