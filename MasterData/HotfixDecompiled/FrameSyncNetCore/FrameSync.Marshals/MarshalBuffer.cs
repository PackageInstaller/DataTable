namespace FrameSync.Marshals
{
	public class MarshalBuffer : IDisposable
	{
		private static byte[] m_switchBuffer = new byte[4096];

		protected int m_length = 0;

		protected IntPtr m_buff = IntPtr.Zero;

		public int Length => m_length;

		public MarshalBuffer(int length = 0)
		{
			m_length = length;
			if (length > 0)
			{
				m_buff = Marshal.AllocHGlobal(length);
			}
		}

		public void Dispose()
		{
			if (m_buff != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(m_buff);
				m_buff = IntPtr.Zero;
			}
			m_length = 0;
		}

		public void AdjustCapacity(int newCapacity)
		{
			int count = m_length;
			if (newCapacity < m_length)
			{
				count = newCapacity;
			}
			IntPtr intPtr = Marshal.AllocHGlobal(newCapacity);
			if (m_buff != IntPtr.Zero)
			{
				Copy(m_buff, 0, intPtr, 0, count);
				Marshal.FreeHGlobal(m_buff);
			}
			m_length = newCapacity;
			m_buff = intPtr;
		}

		public static int Copy(Stream source, IntPtr destination)
		{
			if (source == null)
			{
				throw new ArgumentException("source is null!");
			}
			if (destination == IntPtr.Zero)
			{
				throw new ArgumentException("destination is null");
			}
			lock (m_switchBuffer)
			{
				byte[] switchBuffer = m_switchBuffer;
				IntPtr destination2 = destination;
				int num = 0;
				bool flag = true;
				while (flag)
				{
					int num2 = source.Read(switchBuffer, 0, switchBuffer.Length);
					if (num2 > 0)
					{
						Marshal.Copy(switchBuffer, 0, destination2, num2);
						long value = destination2.ToInt64() + num2;
						destination2 = new IntPtr(value);
						num += num2;
					}
					else
					{
						flag = false;
					}
				}
				return num;
			}
		}

		public static int Copy(IntPtr source, Stream destination, int count)
		{
			if (destination == null)
			{
				throw new ArgumentException("destination is null!");
			}
			if (source == IntPtr.Zero)
			{
				throw new ArgumentException("source is null");
			}
			lock (m_switchBuffer)
			{
				byte[] switchBuffer = m_switchBuffer;
				IntPtr source2 = new IntPtr(source.ToInt64());
				bool flag = true;
				int num = 0;
				int num2 = count % switchBuffer.Length;
				int num3 = count;
				while (flag)
				{
					if (num3 > 0)
					{
						Marshal.Copy(source2, switchBuffer, 0, num2);
						destination.Write(switchBuffer, 0, num2);
						num3 -= num2;
						source2 = new IntPtr(source2.ToInt64() + num2);
						num2 = switchBuffer.Length;
					}
					else
					{
						flag = false;
					}
				}
				return count;
			}
		}

		public static int Copy(IntPtr source, int sourceOffset, IntPtr destination, int destOffset, int count)
		{
			if (source == IntPtr.Zero)
			{
				throw new ArgumentException("source is null!");
			}
			if (destination == IntPtr.Zero)
			{
				throw new ArgumentException("destination is null");
			}
			if (sourceOffset < 0 || destOffset < 0 || count < 0)
			{
				throw new ArgumentException("sourceOffset = 0 or destOffset = 0 or count = 0");
			}
			if (count == 0)
			{
				return 0;
			}
			lock (m_switchBuffer)
			{
				byte[] switchBuffer = m_switchBuffer;
				IntPtr source2 = new IntPtr(source.ToInt64() + sourceOffset);
				IntPtr destination2 = new IntPtr(destination.ToInt64() + destOffset);
				bool flag = true;
				int num = 0;
				int num2 = count % switchBuffer.Length;
				int num3 = count;
				while (flag)
				{
					if (num3 > 0)
					{
						Marshal.Copy(source2, switchBuffer, 0, num2);
						Marshal.Copy(switchBuffer, 0, destination2, num2);
						num3 -= num2;
						source2 = new IntPtr(source2.ToInt64() + num2);
						destination2 = new IntPtr(destination2.ToInt64() + num2);
						num2 = switchBuffer.Length;
					}
					else
					{
						flag = false;
					}
				}
				return count;
			}
		}

		public IntPtr ToPointer()
		{
			return m_buff;
		}

		public int Write(Stream source)
		{
			if (source.Length > m_length)
			{
				throw new ArgumentException("source.Length(" + source.Length + ") > MarshalBuffer.length(" + m_length + ")");
			}
			return Copy(source, m_buff);
		}

		public int Write(byte[] source, int count)
		{
			if (count > source.Length)
			{
				throw new ArgumentException("source.Length(" + source.Length + ") < source.count(" + count + ")");
			}
			if (count > m_length)
			{
				throw new ArgumentException("source.count(" + count + ") > MarshalBuffer.length(" + m_length + ")");
			}
			Marshal.Copy(source, 0, m_buff, count);
			return source.Length;
		}

		public int Read(byte[] destination)
		{
			int num = Math.Min(destination.Length, m_length);
			Marshal.Copy(m_buff, destination, 0, num);
			return num;
		}

		public int Read(Stream destination)
		{
			return Copy(m_buff, destination, m_length);
		}
	}
}
