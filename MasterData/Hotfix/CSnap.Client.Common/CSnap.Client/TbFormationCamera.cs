using cfg.common;

namespace CSnap.Client;

public class TbFormationCamera
{
	private static TbFormationCamera m_instance = new TbFormationCamera();

	public static TbFormationCamera Instance => m_instance;

	public FormationCamera GetData(int cfgId)
	{
		return PbConfigManager.GetTables().TbFormationCamera.Get(cfgId);
	}

	public FormationCamera GetLobbyCameraData()
	{
		return GetData(1);
	}

	public FormationCamera GetLobbyTroopCameraData_1()
	{
		return GetData(3);
	}

	public FormationCamera GetLobbyTroopCameraData_2()
	{
		return GetData(2);
	}

	public FormationCamera GetLobbyTroopCameraData_3()
	{
		return GetData(4);
	}

	public FormationCamera GetLobbyRoleLabelData_1()
	{
		return GetData(6);
	}

	public FormationCamera GetLobbyRoleLabelData_2()
	{
		return GetData(5);
	}

	public FormationCamera GetLobbyRoleLabelData_3()
	{
		return GetData(7);
	}

	public FormationCamera GetTroopRoleLabelData_1()
	{
		return GetData(9);
	}

	public FormationCamera GetTroopRoleLabelData_2()
	{
		return GetData(8);
	}

	public FormationCamera GetTroopRoleLabelData_3()
	{
		return GetData(10);
	}

	public FormationCamera GetLobbyRoleAvatarData_1()
	{
		return GetData(12);
	}

	public FormationCamera GetLobbyRoleAvatarData_2()
	{
		return GetData(11);
	}

	public FormationCamera GetLobbyRoleAvatarData_3()
	{
		return GetData(13);
	}

	public FormationCamera GetTroopRoleAvatarData_1()
	{
		return GetData(15);
	}

	public FormationCamera GetTroopRoleAvatarData_2()
	{
		return GetData(14);
	}

	public FormationCamera GetTroopRoleAvatarData_3()
	{
		return GetData(16);
	}

	public FormationCamera GetRoleDetaiAvatarlData()
	{
		return GetData(17);
	}

	public FormationCamera GetRoleDetailCameraData()
	{
		return GetData(23);
	}

	public FormationCamera GetRoleDetailUpgradeAvatarData()
	{
		return GetData(100);
	}

	public FormationCamera GetRoleDetailUpgradeCameraData()
	{
		return GetData(99);
	}

	public FormationCamera GetRoleDetailInfoAvatarData()
	{
		return GetData(51);
	}

	public FormationCamera GetRoleDetailInfoCameraData()
	{
		return GetData(52);
	}

	public FormationCamera GetRoleDetailInfoCameraEndData()
	{
		return GetData(53);
	}

	public FormationCamera GetRoleGradeAvatarData()
	{
		return GetData(18);
	}

	public FormationCamera GetTroopCameraData()
	{
		return GetData(19);
	}

	public FormationCamera GetTroopCameraData_1()
	{
		return GetData(21);
	}

	public FormationCamera GetTroopCameraData_2()
	{
		return GetData(20);
	}

	public FormationCamera GetTroopCameraData_3()
	{
		return GetData(22);
	}

	public FormationCamera GetRoleGradeCameraData()
	{
		return GetData(24);
	}

	public FormationCamera GetUILobbyRoleLabelData_1()
	{
		return GetData(26);
	}

	public FormationCamera GetUILobbyRoleLabelData_2()
	{
		return GetData(25);
	}

	public FormationCamera GetUILobbyRoleLabelData_3()
	{
		return GetData(27);
	}

	public FormationCamera GetUITroopRoleLabelData_1()
	{
		return GetData(29);
	}

	public FormationCamera GetUITroopRoleLabelData_2()
	{
		return GetData(28);
	}

	public FormationCamera GetUITroopRoleLabelData_3()
	{
		return GetData(30);
	}

	public FormationCamera GetResultRoleAvatarData_Center()
	{
		return GetData(31);
	}

	public FormationCamera GetResultRoleAvatarData_Left()
	{
		return GetData(32);
	}

	public FormationCamera GetResultRoleAvatarData_Right()
	{
		return GetData(33);
	}

	public FormationCamera GetSkinCameraData()
	{
		return GetData(34);
	}

	public FormationCamera GetSkinRoleAvatarData()
	{
		return GetData(35);
	}

	public FormationCamera GetMatchRoomCameraData()
	{
		return GetData(37);
	}

	public FormationCamera GetMatchRoomRoleData_5_1()
	{
		return GetData(38);
	}

	public FormationCamera GetMatchRoomRoleData_5_2()
	{
		return GetData(39);
	}

	public FormationCamera GetMatchRoomRoleData_5_3()
	{
		return GetData(40);
	}

	public FormationCamera GetMatchRoomRoleData_5_4()
	{
		return GetData(41);
	}

	public FormationCamera GetMatchRoomRoleData_5_5()
	{
		return GetData(42);
	}

	public FormationCamera GetMatchRoomRoleData_3_1()
	{
		return GetData(43);
	}

	public FormationCamera GetMatchRoomRoleData_3_2()
	{
		return GetData(44);
	}

	public FormationCamera GetMatchRoomRoleData_3_3()
	{
		return GetData(45);
	}

	public FormationCamera GetMatchRoomUILabelData_3_1()
	{
		return GetData(104);
	}

	public FormationCamera GetMatchRoomUILabelData_3_2()
	{
		return GetData(105);
	}

	public FormationCamera GetMatchRoomUILabelData_3_3()
	{
		return GetData(106);
	}

	public FormationCamera GetMatchRoomUILabelData_5_1()
	{
		return GetData(107);
	}

	public FormationCamera GetMatchRoomUILabelData_5_2()
	{
		return GetData(108);
	}

	public FormationCamera GetMatchRoomUILabelData_5_3()
	{
		return GetData(109);
	}

	public FormationCamera GetMatchRoomUILabelData_5_4()
	{
		return GetData(110);
	}

	public FormationCamera GetMatchRoomUILabelData_5_5()
	{
		return GetData(111);
	}

	public FormationCamera GetNewSkinModelData()
	{
		return GetData(46);
	}

	public FormationCamera GetSkinWeaponCameraData()
	{
		return GetData(47);
	}

	public FormationCamera GetRoleUpgradeMainCameraData()
	{
		return GetData(112);
	}

	public FormationCamera GetRoleUpgradeMainAvatarData()
	{
		return GetData(115);
	}

	public FormationCamera GetRoleUpgradeViewCameraData()
	{
		return GetData(113);
	}

	public FormationCamera GetRoleUpgradeViewAvatarData()
	{
		return GetData(116);
	}

	public FormationCamera GetRoleUpgradeSuccessCameraData()
	{
		return GetData(114);
	}

	public FormationCamera GetRoleUpgradeSuccessAvatarData()
	{
		return GetData(117);
	}

	public FormationCamera GetRoleDetailCameraScaleEndData()
	{
		return GetData(50);
	}

	public FormationCamera GetPerformanceRoleSkinCameraData()
	{
		return GetData(56);
	}

	public FormationCamera GetPerformanceRolePosData()
	{
		return GetData(57);
	}

	public FormationCamera GetPerformanceWeaponSkinCameraData()
	{
		return GetData(58);
	}

	public FormationCamera GetNewRoleSkinCameraData()
	{
		return GetData(60);
	}

	public FormationCamera GetNewWeaponSkinCameraData()
	{
		return GetData(61);
	}

	public FormationCamera GetJumpRoleSkinCameraData()
	{
		return GetData(62);
	}

	public FormationCamera GetJumpRoleSkinRolePosData()
	{
		return GetData(63);
	}

	public FormationCamera GetJumpWeaponSkinCameraData()
	{
		return GetData(64);
	}

	public FormationCamera GetRoleSkinCameraScaleEndPos()
	{
		return GetData(65);
	}

	public FormationCamera GetWeaponSkinCameraScaleEndPos()
	{
		return GetData(66);
	}

	public FormationCamera GetJumpRoleSkinCameraScaleEndPos()
	{
		return GetData(67);
	}

	public FormationCamera GetJumpWeaponSkinCameraScaleEndPos()
	{
		return GetData(68);
	}

	public FormationCamera GetPerformanceWeaponSkinShowCameraData()
	{
		return GetData(69);
	}

	public FormationCamera GetPerformanceWeaponSkinShowRolePosData()
	{
		return GetData(70);
	}

	public FormationCamera GetPerformanceWeaponSkinTargetCameraData()
	{
		return GetData(71);
	}

	public FormationCamera GetPerformanceWeaponSkinTargetPosData()
	{
		return GetData(72);
	}

	public FormationCamera GetShopSkinCameraPosData()
	{
		return GetData(73);
	}

	public FormationCamera GetShopRoleSkinPosData()
	{
		return GetData(74);
	}

	public FormationCamera GetShopWeaponSkinPosData()
	{
		return GetData(136);
	}

	public FormationCamera GetADHeadRolePos()
	{
		return GetData(86);
	}

	public FormationCamera GetADShoulderRolePos()
	{
		return GetData(87);
	}

	public FormationCamera GetADBackRolePos()
	{
		return GetData(88);
	}

	public FormationCamera GetADHeadCameraPos()
	{
		return GetData(89);
	}

	public FormationCamera GetADShoulderCameraPos()
	{
		return GetData(90);
	}

	public FormationCamera GetADBackCameraPos()
	{
		return GetData(91);
	}

	public FormationCamera GetAvatarDecorationCameraPos()
	{
		return GetData(92);
	}

	public FormationCamera GetLevelRewardCamearPos()
	{
		return GetData(101);
	}

	public FormationCamera GetBattleSettleMvpCameraData()
	{
		return GetData(48);
	}

	public FormationCamera GetBattleSettleMvpRoleData()
	{
		return GetData(49);
	}

	public FormationCamera GetBattleSettleOwnerCameraData()
	{
		return GetData(54);
	}

	public FormationCamera GetBattleSettleOwnerRoleData()
	{
		return GetData(55);
	}

	public FormationCamera GetBattleSettleMainCameraStartData()
	{
		return GetData(102);
	}

	public FormationCamera GetBattleSettleMainCameraEndData()
	{
		return GetData(103);
	}

	public FormationCamera GetTERolePos()
	{
		return GetData(118);
	}

	public FormationCamera GetTECameraData()
	{
		return GetData(119);
	}

	public FormationCamera GetGestureRolePos()
	{
		return GetData(120);
	}

	public FormationCamera GetGestureCameraData()
	{
		return GetData(121);
	}

	public FormationCamera GetUserInfoRolePos()
	{
		return GetData(122);
	}

	public FormationCamera GetUserInfoCameraData()
	{
		return GetData(123);
	}

	public FormationCamera GetUserSkinShowRolePos()
	{
		return GetData(124);
	}

	public FormationCamera GetUserSkinShowCameraData()
	{
		return GetData(125);
	}

	public FormationCamera GetUserCardBGData()
	{
		return GetData(126);
	}

	public FormationCamera GetBPRoleData()
	{
		return GetData(128);
	}

	public FormationCamera GetBPShopRoleData()
	{
		return GetData(135);
	}

	public FormationCamera GetBPCameraData()
	{
		return GetData(127);
	}

	public FormationCamera GetBPPreviewRoleData()
	{
		return GetData(133);
	}

	public FormationCamera GetBPPreviewCameraData()
	{
		return GetData(132);
	}

	public FormationCamera GetLotteryRoleData()
	{
		return GetData(131);
	}

	public FormationCamera GetLotteryCameraData()
	{
		return GetData(130);
	}

	public FormationCamera GetLotteryTrailingPosData()
	{
		return GetData(134);
	}

	public FormationCamera GetStorePackRolePosData()
	{
		return GetData(129);
	}

	public FormationCamera GetBanPickPreparePhaseCameraData()
	{
		return GetData(137);
	}

	public FormationCamera GetBanPickPreparePhaseCharacterPosData()
	{
		return GetData(138);
	}

	public FormationCamera GetBanPickFinalPhaseCameraData()
	{
		return GetData(139);
	}

	public FormationCamera GetBanPickFinalPhaseCharacterPosData(int posIndex)
	{
		return GetData(posIndex switch
		{
			1 => 141, 
			2 => 142, 
			3 => 143, 
			4 => 144, 
			_ => 140, 
		});
	}

	public FormationCamera GetActivityRolePos()
	{
		return GetData(145);
	}

	public FormationCamera GetActivityCameraPos()
	{
		return GetData(146);
	}

	public FormationCamera GetOutScreenRoleData()
	{
		return GetData(999);
	}
}
