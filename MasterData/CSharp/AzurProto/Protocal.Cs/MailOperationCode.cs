using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MailOperationCode
{
	[ProtoEnum(Name = "MAIL_OPERATION_OK")]
	MailOperationOk,
	[ProtoEnum(Name = "MAIL_OPERATION_NOT_READY")]
	MailOperationNotReady,
	[ProtoEnum(Name = "MAIL_OPERATION_INVALID_ARGUMENT")]
	MailOperationInvalidArgument,
	[ProtoEnum(Name = "MAIL_OPERATION_INVALID_CURSOR")]
	MailOperationInvalidCursor,
	[ProtoEnum(Name = "MAIL_OPERATION_NOT_FOUND")]
	MailOperationNotFound,
	[ProtoEnum(Name = "MAIL_OPERATION_PROTECTED")]
	MailOperationProtected,
	[ProtoEnum(Name = "MAIL_OPERATION_CONFLICT")]
	MailOperationConflict,
	[ProtoEnum(Name = "MAIL_OPERATION_RESPONSE_TOO_LARGE")]
	MailOperationResponseTooLarge,
	[ProtoEnum(Name = "MAIL_OPERATION_UNKNOWN_ENUM")]
	MailOperationUnknownEnum,
	[ProtoEnum(Name = "MAIL_OPERATION_FAVORITE_LIMIT")]
	MailOperationFavoriteLimit,
	[ProtoEnum(Name = "MAIL_OPERATION_CLAIM_CAPACITY_FULL")]
	MailOperationClaimCapacityFull,
	[ProtoEnum(Name = "MAIL_OPERATION_CLAIM_PARTIAL_CAPACITY_FULL")]
	MailOperationClaimPartialCapacityFull,
	[ProtoEnum(Name = "MAIL_OPERATION_CLAIM_BUSY")]
	MailOperationClaimBusy,
	[ProtoEnum(Name = "MAIL_OPERATION_START_EXPIRED")]
	MailOperationStartExpired,
	[ProtoEnum(Name = "MAIL_OPERATION_CLAIM_PARTIAL_FAILED")]
	MailOperationClaimPartialFailed,
	[ProtoEnum(Name = "MAIL_OPERATION_NO_CLAIMABLE_REWARD")]
	MailOperationNoClaimableReward
}
