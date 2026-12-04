namespace IQIGame.Onigao.GamePlay;

public static class APIUITailingNpc
{
	public static string GetStateIcon(TailingState state)
	{
		return state switch
		{
			TailingState.Danger => "Res/05_Images/Sprite/UITailing/UITailingNpc_StateIcon04.png", 
			TailingState.Warning => "Res/05_Images/Sprite/UITailing/UITailingNpc_StateIcon03.png", 
			_ => "Res/05_Images/Sprite/UITailing/UITailingNpc_StateIcon01.png", 
		};
	}

	public static string GetTailingFillImage(TailingState state)
	{
		return state switch
		{
			TailingState.Safe => "Res/05_Images/Sprite/UITailing/UITailingNpc_StateBar01.png", 
			TailingState.Warning => "Res/05_Images/Sprite/UITailing/UITailingNpc_StateBar02.png", 
			TailingState.Danger => "Res/05_Images/Sprite/UITailing/UITailingNpc_StateBar03.png", 
		};
	}

	public static string GetStateEffect(TailingState state)
	{
		return state switch
		{
			TailingState.Danger => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_zhuizong_hong.prefab", 
			TailingState.Warning => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_zhuizong_huang.prefab", 
			_ => "Res/03_Prefabs/Effect/UI_Effect/FX_UI_zhuizong_lan.prefab", 
		};
	}

	public static string GetSafeEffectPath()
	{
		return "Res/03_Prefabs/Effect/Common_Effect/FX_genzong_loop_01.prefab";
	}

	public static string GetEnterEffectPath()
	{
		return "Res/03_Prefabs/Effect/UI_Effect/FX_UI_EnterTailing_02.prefab";
	}

	public static string GetCountDownEffectPath()
	{
		return "Res/03_Prefabs/Effect/UI_Effect/FX_UI_daojishi_01.prefab";
	}
}
