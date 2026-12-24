namespace AceSdk
{
	public class AceSdkTool
	{
		public static string get_string_from_bytearray_until_zero(byte[] input_bytes)
		{
			if (input_bytes == null || input_bytes.Length == 0)
			{
				return "";
			}
			int count = Array.IndexOf(input_bytes, (byte)0);
			return Encoding.UTF8.GetString(input_bytes, 0, count);
		}

		public static void get_stringbuilder_from_ptr_uft8(StringBuilder output_str, byte[] temp_buffer, IntPtr input_ptr)
		{
			output_str.Length = 0;
			if (!(input_ptr == IntPtr.Zero))
			{
				int i;
				for (i = 0; i < temp_buffer.Length && (temp_buffer[i] = Marshal.ReadByte(input_ptr, i)) != 0; i++)
				{
				}
				if (i > 0)
				{
					output_str.Append(Encoding.UTF8.GetString(temp_buffer, 0, i));
				}
				else
				{
					output_str.Length = 0;
				}
			}
		}

		public static void copy_text_to_unmanaged_array(string source_text, byte[] temp_buffer, IntPtr destination_ptr)
		{
			int num = temp_buffer.Length;
			int num2 = source_text.Length;
			if (num2 > num)
			{
				num2 = num;
			}
			int num3 = Encoding.UTF8.GetBytes(source_text, 0, num2, temp_buffer, 0);
			if (num3 >= temp_buffer.Length)
			{
				num3 = temp_buffer.Length - 1;
			}
			temp_buffer[num3] = 0;
			Marshal.Copy(temp_buffer, 0, destination_ptr, num3 + 1);
		}
	}
}
