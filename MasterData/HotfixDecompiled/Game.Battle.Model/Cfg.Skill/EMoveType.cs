namespace Cfg.Skill
{
	public enum EMoveType
	{
		[OriginalName("EMoveType_Ground")]
		Ground = 0,
		[OriginalName("EMoveType_GroundHit")]
		GroundHit = 1,
		[OriginalName("EMoveType_GroundBlock")]
		GroundBlock = 2,
		[OriginalName("EMoveType_GroundAttack")]
		GroundAttack = 3,
		[OriginalName("EMoveType_GroundLeft")]
		GroundLeft = 4,
		[OriginalName("EMoveType_GroundRight")]
		GroundRight = 5,
		[OriginalName("EMoveType_GroundFront")]
		GroundFront = 6,
		[OriginalName("EMoveType_GroundBehind")]
		GroundBehind = 7,
		[OriginalName("EMoveType_Air")]
		Air = 8,
		[OriginalName("EMoveType_Airhit")]
		Airhit = 9,
		[OriginalName("EMoveType_AirBlock")]
		AirBlock = 10,
		[OriginalName("EMoveType_AirAttack")]
		AirAttack = 11,
		[OriginalName("EMoveType_AirFront")]
		AirFront = 12,
		[OriginalName("EMoveType_AirBehind")]
		AirBehind = 13,
		[OriginalName("EMoveType_GroundHitFront")]
		GroundHitFront = 14,
		[OriginalName("EMoveType_GroundHitBehind")]
		GroundHitBehind = 15,
		[OriginalName("EMoveType_LeftQTE")]
		LeftQte = 16,
		[OriginalName("EMoveType_RightQTE")]
		RightQte = 17,
		[OriginalName("EMoveType_UpQTE")]
		UpQte = 18,
		[OriginalName("EMoveType_DownQTE")]
		DownQte = 19,
		[OriginalName("EMoveType_KeepOld")]
		KeepOld = 9999
	}
}
