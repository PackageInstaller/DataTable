namespace ShaderVariantCollector
{
	internal interface ISTuple
	{
		int Size { get; }

		string ToString(StringBuilder sb);
	}
}
