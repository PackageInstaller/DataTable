namespace Obfuz
{
	public static class EncryptionService<T> where T : IEncryptionScope
	{
		public static IEncryptor _encryptor;

		public static IEncryptor Encryptor
		{
			get
			{
				if (_encryptor == null)
				{
					if (typeof(T) == typeof(DefaultStaticEncryptionScope))
					{
						TextAsset textAsset = Resources.Load<TextAsset>("Obfuz/defaultStaticSecretKey");
						if (textAsset == null)
						{
							throw new FileNotFoundException("[Obfuz] 静态密钥资源不存在。请确认 Assets/Resources/Obfuz/defaultStaticSecretKey.bytes 已生成并打入包体。" + $" platform={Application.platform}");
						}
						_encryptor = new GeneratedEncryptionVirtualMachine(textAsset.bytes);
					}
					else if (typeof(T) == typeof(DefaultDynamicEncryptionScope))
					{
						TextAsset textAsset2 = Resources.Load<TextAsset>("Obfuz/defaultDynamicSecretKey");
						if (textAsset2 == null)
						{
							throw new FileNotFoundException("[Obfuz] 动态密钥资源不存在。请确认 Assets/Resources/Obfuz/defaultDynamicSecretKey.bytes 已生成并打入包体。" + $" platform={Application.platform}");
						}
						_encryptor = new GeneratedEncryptionVirtualMachine(textAsset2.bytes);
					}
				}
				return _encryptor;
			}
			set
			{
				_encryptor = value;
			}
		}

		public static void EncryptBlock(byte[] data, int ops, int salt)
		{
			Encryptor.EncryptBlock(data, ops, salt);
		}

		public static void DecryptBlock(byte[] data, int ops, int salt)
		{
			Encryptor.DecryptBlock(data, ops, salt);
		}

		public static int Encrypt(int value, int opts, int salt)
		{
			return Encryptor.Encrypt(value, opts, salt);
		}

		public static int Decrypt(int value, int opts, int salt)
		{
			return Encryptor.Decrypt(value, opts, salt);
		}

		public static long Encrypt(long value, int opts, int salt)
		{
			return Encryptor.Encrypt(value, opts, salt);
		}

		public static long Decrypt(long value, int opts, int salt)
		{
			return Encryptor.Decrypt(value, opts, salt);
		}

		public static float Encrypt(float value, int opts, int salt)
		{
			return Encryptor.Encrypt(value, opts, salt);
		}

		public static float Decrypt(float value, int opts, int salt)
		{
			return Encryptor.Decrypt(value, opts, salt);
		}

		public static double Encrypt(double value, int opts, int salt)
		{
			return Encryptor.Encrypt(value, opts, salt);
		}

		public static double Decrypt(double value, int opts, int salt)
		{
			return Encryptor.Decrypt(value, opts, salt);
		}

		public static byte[] Encrypt(byte[] value, int offset, int length, int opts, int salt)
		{
			return Encryptor.Encrypt(value, offset, length, opts, salt);
		}

		public static byte[] Decrypt(byte[] value, int offset, int byteLength, int ops, int salt)
		{
			return Encryptor.Decrypt(value, offset, byteLength, ops, salt);
		}

		public static byte[] Encrypt(string value, int ops, int salt)
		{
			return Encryptor.Encrypt(value, ops, salt);
		}

		public static string DecryptString(byte[] value, int offset, int stringBytesLength, int ops, int salt)
		{
			return Encryptor.DecryptString(value, offset, stringBytesLength, ops, salt);
		}

		public static int DecryptFromRvaInt(byte[] data, int offset, int ops, int salt)
		{
			return Decrypt(BitConverter.ToInt32(data, offset), ops, salt);
		}

		public static long DecryptFromRvaLong(byte[] data, int offset, int ops, int salt)
		{
			return Decrypt(BitConverter.ToInt64(data, offset), ops, salt);
		}

		public static float DecryptFromRvaFloat(byte[] data, int offset, int ops, int salt)
		{
			return Decrypt(BitConverter.ToSingle(data, offset), ops, salt);
		}

		public static double DecryptFromRvaDouble(byte[] data, int offset, int ops, int salt)
		{
			return Decrypt(BitConverter.ToDouble(data, offset), ops, salt);
		}

		public static string DecryptFromRvaString(byte[] data, int offset, int length, int ops, int salt)
		{
			return DecryptString(data, offset, length, ops, salt);
		}

		public static byte[] DecryptFromRvaBytes(byte[] data, int offset, int bytesLength, int ops, int salt)
		{
			return Decrypt(data, offset, bytesLength, ops, salt);
		}

		public static void DecryptInitializeArray(Array arr, RuntimeFieldHandle field, int length, int ops, int salt)
		{
			Encryptor.DecryptInitializeArray(arr, field, length, ops, salt);
		}
	}
}
