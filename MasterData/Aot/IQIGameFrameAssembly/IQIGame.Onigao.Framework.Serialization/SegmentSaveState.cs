namespace IQIGame.Onigao.Framework.Serialization;

public readonly struct SegmentSaveState(int readerIndex, int writerIndex)
{
	public int ReaderIndex { get; } = readerIndex;

	public int WriterIndex { get; } = writerIndex;
}
