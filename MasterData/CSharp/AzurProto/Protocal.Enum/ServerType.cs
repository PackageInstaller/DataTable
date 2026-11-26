using ProtoBuf;

namespace Protocal.Enum;

[ProtoContract]
public enum ServerType
{
	SvrTypeBegin,
	SvrTypeCenterServer,
	SvrTypeLoginServer,
	SvrTypeGameServer,
	SvrTypeSceMgrServer,
	SvrTypeDBServer,
	SvrTypeRouter,
	SvrTypeGateServer,
	SvrTypePlatformServer,
	SvrTypeMatchServer,
	SvrTypeBiLogServer,
	SvrTypeMax
}
