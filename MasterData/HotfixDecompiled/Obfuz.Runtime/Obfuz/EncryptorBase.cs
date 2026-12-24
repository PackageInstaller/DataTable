namespace Obfuz
{
	public abstract class EncryptorBase : IEncryptor
	{
		public abstract int OpCodeCount { get; }

		public static int[] ConvertToIntKey(byte[] key)
		{
			int[] array = new int[key.Length / 4];
			Buffer.BlockCopy(key, 0, array, 0, key.Length);
			return array;
		}

		public abstract int Encrypt(int value, int opts, int salt);

		public abstract int Decrypt(int value, int opts, int salt);

		public virtual long Encrypt(long value, int opts, int salt)
		{
			int value2 = (int)value;
			int value3 = (int)(value >> 32);
			int num = Encrypt(value2, opts, salt);
			return ((long)Encrypt(value3, opts, salt) << 32) | (uint)num;
		}

		public virtual long Decrypt(long value, int opts, int salt)
		{
			int value2 = (int)value;
			int value3 = (int)(value >> 32);
			int num = Decrypt(value2, opts, salt);
			return ((long)Decrypt(value3, opts, salt) << 32) | (uint)num;
		}

		public unsafe virtual float Encrypt(float value, int opts, int salt)
		{
			if (float.IsNaN(value) || float.IsInfinity(value))
			{
				return value;
			}
			float* num = &value;
			int num2 = 0x7FFFFF & Decrypt(43981, opts, salt);
			*(int*)num ^= num2;
			return value;
		}

		public unsafe virtual float Decrypt(float value, int opts, int salt)
		{
			if (float.IsNaN(value) || float.IsInfinity(value))
			{
				return value;
			}
			float* num = &value;
			int num2 = 0x7FFFFF & Decrypt(43981, opts, salt);
			*(int*)num ^= num2;
			return value;
		}

		public unsafe virtual double Encrypt(double value, int opts, int salt)
		{
			if (double.IsNaN(value) || double.IsInfinity(value))
			{
				return value;
			}
			double* num = &value;
			long num2 = 0xFFFFFFFFFFFFFL & Decrypt(2864434397L, opts, salt);
			*(long*)num ^= num2;
			return value;
		}

		public unsafe virtual double Decrypt(double value, int opts, int salt)
		{
			if (double.IsNaN(value) || double.IsInfinity(value))
			{
				return value;
			}
			double* num = &value;
			long num2 = 0xFFFFFFFFFFFFFL & Decrypt(2864434397L, opts, salt);
			*(long*)num ^= num2;
			return value;
		}

		public unsafe virtual byte[] Encrypt(byte[] value, int offset, int length, int ops, int salt)
		{
			if (length == 0)
			{
				return Array.Empty<byte>();
			}
			byte[] array = new byte[length];
			int num = length >> 2;
			if ((offset & 3) != 0)
			{
				Buffer.BlockCopy(value, offset, array, 0, length);
				fixed (byte* ptr = &array[0])
				{
					int* ptr2 = (int*)ptr;
					int num2 = 0;
					for (int i = 0; i < num; i++)
					{
						num2 = (ptr2[i] = num2 ^ Encrypt(ptr2[i], ops, salt));
					}
				}
				for (int j = num * 4; j < length; j++)
				{
					array[j] = (byte)(array[j] ^ salt);
				}
			}
			else
			{
				fixed (byte* ptr3 = &value[offset])
				{
					fixed (byte* ptr4 = &array[0])
					{
						int* ptr5 = (int*)ptr3;
						int* ptr6 = (int*)ptr4;
						int num3 = 0;
						for (int k = 0; k < num; k++)
						{
							num3 = (ptr6[k] = num3 ^ Encrypt(ptr5[k], ops, salt));
						}
					}
				}
				for (int l = num * 4; l < length; l++)
				{
					array[l] = (byte)(value[offset + l] ^ salt);
				}
			}
			return array;
		}

		public unsafe virtual byte[] Decrypt(byte[] value, int offset, int length, int ops, int salt)
		{
			if (length == 0)
			{
				return Array.Empty<byte>();
			}
			byte[] array = new byte[length];
			int num = length >> 2;
			if ((offset & 3) != 0)
			{
				Buffer.BlockCopy(value, offset, array, 0, length);
				fixed (byte* ptr = &array[0])
				{
					int* ptr2 = (int*)ptr;
					int num2 = 0;
					for (int i = 0; i < num; i++)
					{
						int num3 = num2;
						num2 = ptr2[i];
						ptr2[i] = Decrypt(num2 ^ num3, ops, salt);
					}
				}
				for (int j = num * 4; j < length; j++)
				{
					array[j] = (byte)(array[j] ^ salt);
				}
			}
			else
			{
				fixed (byte* ptr3 = &value[offset])
				{
					fixed (byte* ptr4 = &array[0])
					{
						int* ptr5 = (int*)ptr3;
						int* ptr6 = (int*)ptr4;
						int num4 = 0;
						for (int k = 0; k < num; k++)
						{
							int num5 = num4;
							num4 = ptr5[k];
							ptr6[k] = Decrypt(num4 ^ num5, ops, salt);
						}
					}
				}
				for (int l = num * 4; l < length; l++)
				{
					array[l] = (byte)(value[offset + l] ^ salt);
				}
			}
			return array;
		}

		public virtual byte[] Encrypt(string value, int ops, int salt)
		{
			if (value.Length == 0)
			{
				return Array.Empty<byte>();
			}
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			return Encrypt(bytes, 0, bytes.Length, ops, salt);
		}

		public virtual string DecryptString(byte[] value, int offset, int length, int ops, int salt)
		{
			if (length == 0)
			{
				return string.Empty;
			}
			byte[] bytes = Decrypt(value, offset, length, ops, salt);
			return Encoding.UTF8.GetString(bytes);
		}

		public unsafe virtual void EncryptBlock(byte[] data, int ops, int salt)
		{
			int num = data.Length;
			int num2 = num >> 2;
			fixed (byte* ptr = &data[0])
			{
				int* ptr2 = (int*)ptr;
				int num3 = 0;
				for (int i = 0; i < num2; i++)
				{
					num3 = (ptr2[i] = num3 ^ Encrypt(ptr2[i], ops, salt));
				}
			}
			for (int j = num2 * 4; j < num; j++)
			{
				data[j] = (byte)(data[j] ^ salt);
			}
		}

		public unsafe virtual void DecryptBlock(byte[] data, int ops, int salt)
		{
			fixed (byte* data2 = &data[0])
			{
				DecryptBlock(data2, data.Length, ops, salt);
			}
		}

		private unsafe void DecryptBlock(byte* data, int length, int ops, int salt)
		{
			int num = length >> 2;
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				int num3 = num2;
				num2 = ((int*)data)[i];
				((int*)data)[i] = Decrypt(num3 ^ num2, ops, salt);
			}
			for (int j = num * 4; j < length; j++)
			{
				data[j] = (byte)(data[j] ^ salt);
			}
		}

		public unsafe virtual void DecryptInitializeArray(Array arr, RuntimeFieldHandle field, int length, int ops, int salt)
		{
			RuntimeHelpers.InitializeArray(arr, field);
			if (arr is byte[] array)
			{
				fixed (byte* data = &array[0])
				{
					DecryptBlock(data, length, ops, salt);
				}
				return;
			}
			if (arr is int[] array2)
			{
				fixed (int* data2 = &array2[0])
				{
					DecryptBlock((byte*)data2, length, ops, salt);
				}
				return;
			}
			if (arr is long[] array3)
			{
				fixed (long* data3 = &array3[0])
				{
					DecryptBlock((byte*)data3, length, ops, salt);
				}
				return;
			}
			if (arr is sbyte[] array4)
			{
				fixed (sbyte* data4 = &array4[0])
				{
					DecryptBlock((byte*)data4, length, ops, salt);
				}
				return;
			}
			if (arr is short[] array5)
			{
				fixed (short* data5 = &array5[0])
				{
					DecryptBlock((byte*)data5, length, ops, salt);
				}
				return;
			}
			if (arr is ushort[] array6)
			{
				fixed (ushort* data6 = &array6[0])
				{
					DecryptBlock((byte*)data6, length, ops, salt);
				}
				return;
			}
			if (arr is uint[] array7)
			{
				fixed (uint* data7 = &array7[0])
				{
					DecryptBlock((byte*)data7, length, ops, salt);
				}
				return;
			}
			if (arr is ulong[] array8)
			{
				fixed (ulong* data8 = &array8[0])
				{
					DecryptBlock((byte*)data8, length, ops, salt);
				}
				return;
			}
			if (arr is float[] array9)
			{
				fixed (float* data9 = &array9[0])
				{
					DecryptBlock((byte*)data9, length, ops, salt);
				}
				return;
			}
			if (arr is double[] array10)
			{
				fixed (double* data10 = &array10[0])
				{
					DecryptBlock((byte*)data10, length, ops, salt);
				}
				return;
			}
			void* data11 = UnsafeUtility.PinGCArrayAndGetDataAddress(arr, out var gcHandle);
			try
			{
				DecryptBlock((byte*)data11, length, ops, salt);
			}
			finally
			{
				UnsafeUtility.ReleaseGCObject(gcHandle);
			}
		}
	}
}
