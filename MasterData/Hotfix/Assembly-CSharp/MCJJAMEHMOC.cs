public static class MCJJAMEHMOC
{
	private const LJEDEACNLEH GKOJPDGPIGI = LJEDEACNLEH.Visible | LJEDEACNLEH.Face | LJEDEACNLEH.Anim | LJEDEACNLEH.Move;

	private const LJEDEACNLEH OAHAGEILIBI = LJEDEACNLEH.Visible | LJEDEACNLEH.Face | LJEDEACNLEH.Anim;

	private const LJEDEACNLEH GAIMHKOAEKF = LJEDEACNLEH.Visible | LJEDEACNLEH.Place | LJEDEACNLEH.Face | LJEDEACNLEH.Anim | LJEDEACNLEH.Move | LJEDEACNLEH.Shoot;

	public static string BMDAHAHOJOL(LJEDEACNLEH LADEAMDNBOM)
	{
		return LADEAMDNBOM switch
		{
			LJEDEACNLEH.Visible => "显隐", 
			LJEDEACNLEH.Place => "瞬时置位", 
			LJEDEACNLEH.Face => "转向", 
			LJEDEACNLEH.Anim => "播放动作", 
			LJEDEACNLEH.Move => "位移", 
			LJEDEACNLEH.Perform => "接管表演", 
			_ => "无", 
		};
	}

	public static string OHCHHPILNPP(BCJLKHJCCAL KAAFGNGLFGL)
	{
		return KAAFGNGLFGL switch
		{
			BCJLKHJCCAL.Character => "玩家", 
			BCJLKHJCCAL.Enemy => "怪物", 
			BCJLKHJCCAL.Npc => "NPC", 
			_ => "未知", 
		};
	}

	public static string HBHHEPEMMGM(INAFPMBCJEN MOOIAKONNFG)
	{
		if (MOOIAKONNFG != INAFPMBCJEN.Spawn)
		{
			return "第一层(场上已有)";
		}
		return "第二层(演出新建)";
	}

	public static LJEDEACNLEH CCCHNOOEEGB(INAFPMBCJEN MOOIAKONNFG, BCJLKHJCCAL KAAFGNGLFGL)
	{
		if (MOOIAKONNFG == INAFPMBCJEN.Spawn)
		{
			return LJEDEACNLEH.Visible | LJEDEACNLEH.Place | LJEDEACNLEH.Face | LJEDEACNLEH.Anim | LJEDEACNLEH.Move | LJEDEACNLEH.Shoot;
		}
		switch (KAAFGNGLFGL)
		{
		case BCJLKHJCCAL.Character:
		case BCJLKHJCCAL.Enemy:
			return LJEDEACNLEH.Visible | LJEDEACNLEH.Face | LJEDEACNLEH.Anim | LJEDEACNLEH.Move;
		case BCJLKHJCCAL.Npc:
			return LJEDEACNLEH.Visible | LJEDEACNLEH.Face | LJEDEACNLEH.Anim;
		default:
			return LJEDEACNLEH.None;
		}
	}
}
