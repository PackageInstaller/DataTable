namespace GCloud
{
	public abstract class ApolloBufferBase
	{
		public bool Encode(out byte[] buffer)
		{
			try
			{
				ApolloBufferWriter apolloBufferWriter = new ApolloBufferWriter();
				BeforeEncode(apolloBufferWriter);
				WriteTo(apolloBufferWriter);
				buffer = apolloBufferWriter.GetBufferData();
				return true;
			}
			catch (Exception)
			{
				buffer = null;
				return false;
			}
		}

		public bool Encode(ApolloBufferWriter writer)
		{
			if (writer == null)
			{
				return false;
			}
			try
			{
				BeforeEncode(writer);
				WriteTo(writer);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		public bool Decode(byte[] data)
		{
			if (data != null)
			{
				try
				{
					ApolloBufferReader reader = new ApolloBufferReader(data);
					BeforeDecode(reader);
					ReadFrom(reader);
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			}
			return false;
		}

		public bool Decode(ApolloBufferReader reader)
		{
			if (reader != null)
			{
				try
				{
					BeforeDecode(reader);
					ReadFrom(reader);
					return true;
				}
				catch (Exception)
				{
					return false;
				}
			}
			return false;
		}

		public abstract void WriteTo(ApolloBufferWriter writer);

		public abstract void ReadFrom(ApolloBufferReader reader);

		protected virtual void BeforeEncode(ApolloBufferWriter writer)
		{
		}

		protected virtual void BeforeDecode(ApolloBufferReader reader)
		{
		}
	}
}
