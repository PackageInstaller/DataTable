public class NNIOMOPACHA
{
	public LKLMENKHLFH DAMAFFHJCHG;

	public float HKLMIDDLBAG;

	private float[] DCPCHCDACFN = new float[3];

	private bool OIOADMGILPL;

	private float ONFNDJIJMOI;

	private KHBADIGPEIO IKDAPCMDKBB;

	public float KGDFBBOLGIH()
	{
		if (OIOADMGILPL)
		{
			ONFNDJIJMOI = KGEIFJOHLAD();
			OIOADMGILPL = false;
		}
		return ONFNDJIJMOI;
	}

	private float KGEIFJOHLAD()
	{
		ONFNDJIJMOI = (HKLMIDDLBAG + DCPCHCDACFN[0]) * (1f + HLOFELBABKB.HCLHNOJNOJK(DCPCHCDACFN[1])) + DCPCHCDACFN[2];
		if (IKDAPCMDKBB != null && IKDAPCMDKBB.DAMAFFHJCHG)
		{
			ONFNDJIJMOI = HLOFELBABKB.HCLHNOJNOJK(ONFNDJIJMOI);
		}
		return ONFNDJIJMOI;
	}

	public void KKDPKKJAADO(HOFJKJCOKHO GIANBBJADPH, float NECKPKCEBJM)
	{
		DCPCHCDACFN[(int)GIANBBJADPH] += NECKPKCEBJM;
		OIOADMGILPL = true;
	}

	public void PEFGBFCCCDI(float NECKPKCEBJM)
	{
		HKLMIDDLBAG += NECKPKCEBJM;
		OIOADMGILPL = true;
	}

	public void GGMBBFPLMHH(LKLMENKHLFH PAPJDGEPNMB)
	{
		if (PAPJDGEPNMB != LKLMENKHLFH.Start)
		{
			IKDAPCMDKBB = LKPKEOCIFAI.MKBDJHHJPPC.GetDataById((uint)PAPJDGEPNMB);
		}
		DAMAFFHJCHG = PAPJDGEPNMB;
		HKLMIDDLBAG = 0f;
		ONFNDJIJMOI = 0f;
		for (int i = 0; i < DCPCHCDACFN.Length; i++)
		{
			DCPCHCDACFN[i] = 0f;
		}
		OIOADMGILPL = true;
	}

	public void LANEEGDOJEP(float NECKPKCEBJM)
	{
		HKLMIDDLBAG = NECKPKCEBJM;
		OIOADMGILPL = true;
	}

	public static string NIGKHJDMIPO(LKLMENKHLFH DDGNMKAKPDI)
	{
		switch (DDGNMKAKPDI)
		{
		case LKLMENKHLFH.HpMax:
			return "生命上限";
		case LKLMENKHLFH.Attack:
			return "攻击力";
		case LKLMENKHLFH.Speed:
			return "移动速度";
		case LKLMENKHLFH.Outview_Speed:
			return "视区外移动速度";
		case LKLMENKHLFH.Attack_Speed:
			return "攻击速度";
		case LKLMENKHLFH.Bullet_Speed:
			return "弹道速度";
		case LKLMENKHLFH.Shoot_Range:
			return "子弹射程";
		case LKLMENKHLFH.Bullet_Number:
			return "子弹数量";
		case LKLMENKHLFH.Bullet_Diffusion_Angle:
			return "扩散角度";
		case LKLMENKHLFH.Bullet_Size:
			return "子弹大小";
		case LKLMENKHLFH.Repel_Size:
			return "击退系数";
		case LKLMENKHLFH.Bullet_Collision:
			return "子弹碰撞数量";
		case LKLMENKHLFH.Crit:
			return "暴击率";
		case LKLMENKHLFH.Crit_mult:
			return "暴击伤害";
		case LKLMENKHLFH.Shield_Hpmax:
			return "临时生命值上限";
		case LKLMENKHLFH.Scale:
			return "角色大小";
		case LKLMENKHLFH.Collect_Radius:
			return "拾取经验范围";
		case LKLMENKHLFH.Hit_Damage_Fix:
			return "主动子弹伤害固定变化";
		case LKLMENKHLFH.Hit_Damage_Percent:
			return "主动子弹伤害百分比变化";
		case LKLMENKHLFH.Behit_Damage:
			return "受到伤害变化";
		case LKLMENKHLFH.ChangeToSheildHp:
			return "回血转换额外生命值";
		case LKLMENKHLFH.Buff_Damage_Percent:
			return "buff伤害变化百分比";
		case LKLMENKHLFH.Buff_Damage_Fix:
			return "buff伤害变化固定";
		case LKLMENKHLFH.Repel_Resist:
			return "击退抗性";
		case LKLMENKHLFH.All_Moster_Hp:
			return "全局怪物生命百分比变化";
		case LKLMENKHLFH.All_Moster_Speed:
			return "全局怪物移速百分比变化";
		case LKLMENKHLFH.Start:
		case LKLMENKHLFH.Max:
			return "未定义";
		default:
			return "未知属性类型";
		}
	}

	public void KJIKAAIHAGN(HOFJKJCOKHO GIANBBJADPH, float NECKPKCEBJM)
	{
		DCPCHCDACFN[(int)GIANBBJADPH] -= NECKPKCEBJM;
		OIOADMGILPL = true;
	}
}
