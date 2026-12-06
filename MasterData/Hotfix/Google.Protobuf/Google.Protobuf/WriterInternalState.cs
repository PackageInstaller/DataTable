using System;

namespace Google.Protobuf;

internal struct WriterInternalState : ValueType
{
	internal int limit;

	internal int position;

	internal WriteBufferHelper writeBufferHelper;

	internal CodedOutputStream CodedOutputStream => writeBufferHelper.CodedOutputStream;
}
