using System;

namespace Azur.Gameplay.Core.Net;

internal static class ProtoDeserializeFailureReporter
{
	internal static void Report(ushort protoId, Type messageType, Exception exception, EProtoDeserializeFailureType failureType)
	{
	}

	internal static void Update()
	{
	}
}
