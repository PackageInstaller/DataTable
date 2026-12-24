namespace COSXML.Model.Object
{
	public sealed class AppendObjectResult : CosResult
	{
		public long nextAppendPosition { get; set; }

		internal override void InternalParseResponseHeaders()
		{
			responseHeaders.TryGetValue("x-cos-next-append-position", out var value);
			if (value != null && value.Count > 0 && long.TryParse(value[0], out var result))
			{
				nextAppendPosition = result;
			}
		}
	}
}
