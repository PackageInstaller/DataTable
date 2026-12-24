namespace System.Diagnostics.Tracing
{
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class EventAttribute : Attribute
	{
		private int EventId { set; }

		public EventLevel Level { set; }

		public EventKeywords Keywords { set; }

		public EventOpcode Opcode { set; }

		public string Message { set; }

		public EventTask Task { set; }

		public EventAttribute(int eventId)
		{
			EventId = eventId;
		}
	}
}
