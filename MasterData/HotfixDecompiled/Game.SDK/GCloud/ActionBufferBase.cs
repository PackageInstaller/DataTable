namespace GCloud
{
	public abstract class ActionBufferBase : ApolloBufferBase
	{
		private int action;

		public int Action
		{
			get
			{
				return action;
			}
			protected set
			{
				action = value;
			}
		}

		protected ActionBufferBase()
		{
		}

		protected ActionBufferBase(int action)
		{
			this.action = action;
		}

		protected override void BeforeEncode(ApolloBufferWriter writer)
		{
			writer.Write(Action);
		}

		protected override void BeforeDecode(ApolloBufferReader reader)
		{
			reader.Read(ref action);
		}
	}
}
