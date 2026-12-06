using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class GEJDDAMFEIB
{
	public bool LNNLPNAHFGH;

	public GECFJGCHJLE EPPBMNECGHD;

	protected float DNFPLPJENID;

	private float KMFNIOKKHED;

	private bool LDMAPJCJJBA;

	private List<DOEPHGHHFGM> GFEIKBNBDCC = new List<DOEPHGHHFGM>();

	protected List<JMKLFMHKNJN> LAFFMDPCCGF = new List<JMKLFMHKNJN>();

	protected JMKLFMHKNJN DKOGCIMDBBG;

	public virtual void DBLNKDNPLBF(GECFJGCHJLE JOFKDJEAKKC)
	{
	}

	public virtual void EKAPGCHIKMP(bool OAOGNLALFOE)
	{
		LNNLPNAHFGH = OAOGNLALFOE;
		for (int i = 0; i < GFEIKBNBDCC.Count; i++)
		{
			GFEIKBNBDCC.get_Item(i).EKAPGCHIKMP(OAOGNLALFOE);
		}
		GFEIKBNBDCC.Clear();
		for (int j = 0; j < LAFFMDPCCGF.Count; j++)
		{
			if (EPPBMNECGHD.NAABFNGMJBN == 1 && !LAFFMDPCCGF.get_Item(j).LNNLPNAHFGH && LAFFMDPCCGF.get_Item(j).LADEFIDHCGF(this))
			{
				Transform transform = LAFFMDPCCGF.get_Item(j).NPOBPNMFFBB;
				if (transform != null)
				{
					MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
					transform.GetComponentInChildren<Renderer>().GetPropertyBlock(materialPropertyBlock);
					ColorUtility.TryParseHtmlString("#FFFFFF", out var color);
					materialPropertyBlock.SetColor("_MainColor", color);
					transform.GetComponentInChildren<Renderer>().SetPropertyBlock(materialPropertyBlock);
				}
			}
		}
	}

	public bool PKAOKJDLDDN(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN CADAAEOBODM)
	{
		DKOGCIMDBBG = EBMBKEMFICN;
		float num = HLOFELBABKB.IKGGLHFGFJJ();
		List<JMKLFMHKNJN> list = HLOFELBABKB.NLMJBDAINGK(EBMBKEMFICN, (NNLNGBBKEAB)EPPBMNECGHD.KKGEHCPMFDC, CADAAEOBODM);
		List<JMKLFMHKNJN> kBOKJMHFPFK = new List<JMKLFMHKNJN> { EBMBKEMFICN };
		DNFPLPJENID = HLOFELBABKB.LFJCBBNFKIB(EPPBMNECGHD.FJGEBJEBPJG, kBOKJMHFPFK, null);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (!HLOFELBABKB.MIKNHPJDPHF((GJPAEHGPFOC)EPPBMNECGHD.CADLAMMEJAC, EPPBMNECGHD.EKOCGOKHGKE, EPPBMNECGHD.BPOBLAOIBKD, kBOKJMHFPFK, list.get_Item(i)))
			{
				continue;
			}
			float num2 = HLOFELBABKB.LFJCBBNFKIB(EPPBMNECGHD.KJEOKHODGJG, kBOKJMHFPFK, list.get_Item(i));
			if (num > num2)
			{
				continue;
			}
			bool flag2 = PEGOFJHGEBN(EBMBKEMFICN, list.get_Item(i));
			if (flag2)
			{
				list.get_Item(i).GCLLBDNKIEK(this);
				LAFFMDPCCGF.Add(list.get_Item(i));
				if (EPPBMNECGHD.NAABFNGMJBN == 1)
				{
					Transform transform = list.get_Item(i).NPOBPNMFFBB;
					if (transform != null)
					{
						MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
						transform.GetComponentInChildren<Renderer>().GetPropertyBlock(materialPropertyBlock);
						ColorUtility.TryParseHtmlString("#" + EPPBMNECGHD.KFEDBNIBDNK, out var color);
						materialPropertyBlock.SetColor("_MainColor", color);
						transform.GetComponentInChildren<Renderer>().SetPropertyBlock(materialPropertyBlock);
					}
				}
			}
			flag |= flag2;
		}
		return flag;
	}

	public void LEHMAPKLIKO(int FKOKEAEMJJB)
	{
		EPPBMNECGHD = LKPKEOCIFAI.GHKNGIIIPCM.GetDataById(FKOKEAEMJJB);
		DBLNKDNPLBF(EPPBMNECGHD);
	}

	public static string OBKDHNJCAEJ(OJMNMLEPNHP DPGPDCIMDHA)
	{
		return DPGPDCIMDHA switch
		{
			OJMNMLEPNHP.CreateArea => "区域/地形/光环生成", 
			OJMNMLEPNHP.ChangeHitPrecent => "对持有某种/类buff的目标造成伤害变化", 
			OJMNMLEPNHP.Imprison => "禁锢", 
			OJMNMLEPNHP.PauseSpine => "暂停除特效以外所有的东西，并在期间禁用操作", 
			OJMNMLEPNHP.ExChangeToSheild => "受到治疗时若满血，则转为获得等量的临时生命值", 
			OJMNMLEPNHP.Invincible => "无敌", 
			OJMNMLEPNHP.ChangeAttr => "属性变化", 
			OJMNMLEPNHP.ChangeEffect => "改变主动子弹特效、受击特效", 
			OJMNMLEPNHP.LimitAttribute => "限制属性上限", 
			OJMNMLEPNHP.DestroyOtherBullet => "主动子弹变得可以销毁敌方弹幕", 
			OJMNMLEPNHP.LightRing => "光环", 
			OJMNMLEPNHP.AddTag => "赋予子弹特定tag", 
			OJMNMLEPNHP.MultipleRejectionShields => "次数抵挡护盾", 
			OJMNMLEPNHP.StopShoot => "停止射击", 
			OJMNMLEPNHP.LimitAttrAndBack => "限制属性上限，会回退", 
			_ => "未知buff结果类型:" + DPGPDCIMDHA, 
		};
	}

	public float EGOLILKGCHH()
	{
		return DNFPLPJENID;
	}

	public virtual bool PEGOFJHGEBN(JMKLFMHKNJN EBMBKEMFICN, JMKLFMHKNJN GEEIOAEFEIG)
	{
		for (int i = 0; i < EPPBMNECGHD.GIJACPNFDLI.Count; i++)
		{
			if (EPPBMNECGHD.GHNIPGEEMII == 1)
			{
				GFEIKBNBDCC.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)EPPBMNECGHD.GIJACPNFDLI[i], EBMBKEMFICN, 1, DNFPLPJENID, null, EBMBKEMFICN is GBKHJPLILON || EBMBKEMFICN is OPOOFCOIBAB) as DOEPHGHHFGM);
			}
			else
			{
				GFEIKBNBDCC.Add(Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)EPPBMNECGHD.GIJACPNFDLI[i], GEEIOAEFEIG, 1, DNFPLPJENID) as DOEPHGHHFGM);
			}
		}
		return false;
	}
}
