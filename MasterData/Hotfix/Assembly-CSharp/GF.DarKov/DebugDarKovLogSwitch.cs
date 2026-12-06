using System.Collections.Generic;
using LogEngine;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public class DebugDarKovLogSwitch : DarKovMonoDebugBase<DebugDarKovLogSwitch>
{
	public sealed class LPMKMFHAMKM
	{
		private PJDBODEGLEI DCFFMDIAIEE;

		public string GNFCOGGNDKE => DCFFMDIAIEE.MOLMKCBPIAH + " —— " + DCFFMDIAIEE.CBKAMNBKFLA;

		public bool NMINPBGOKGF
		{
			get
			{
				return DCFFMDIAIEE.DILFPGIMHLH.GMBACJEEACH();
			}
			set
			{
				DCFFMDIAIEE.DILFPGIMHLH.FEFCMDCNIAL(value);
			}
		}

		private bool GDKLDFJDHDO => DCFFMDIAIEE.ODFIHBGBHJP.Count > 0;

		private string FOKIOECCAMI
		{
			get
			{
				if (!GDKLDFJDHDO)
				{
					return "";
				}
				return DCFFMDIAIEE.ODFIHBGBHJP.get_Item(0).MJLOJFKOEED;
			}
		}

		public bool GADNOHEPMBM
		{
			get
			{
				if (GDKLDFJDHDO)
				{
					return DCFFMDIAIEE.ODFIHBGBHJP.get_Item(0).GMBACJEEACH();
				}
				return false;
			}
			set
			{
				if (GDKLDFJDHDO)
				{
					DCFFMDIAIEE.ODFIHBGBHJP.get_Item(0).FEFCMDCNIAL(value);
				}
			}
		}

		private bool LNHNGPGJOIM => DCFFMDIAIEE.ODFIHBGBHJP.Count > 1;

		private string HHPGPKKJBOA
		{
			get
			{
				if (!LNHNGPGJOIM)
				{
					return "";
				}
				return DCFFMDIAIEE.ODFIHBGBHJP.get_Item(1).MJLOJFKOEED;
			}
		}

		public bool MCCDMMNPJAC
		{
			get
			{
				if (LNHNGPGJOIM)
				{
					return DCFFMDIAIEE.ODFIHBGBHJP.get_Item(1).GMBACJEEACH();
				}
				return false;
			}
			set
			{
				if (LNHNGPGJOIM)
				{
					DCFFMDIAIEE.ODFIHBGBHJP.get_Item(1).FEFCMDCNIAL(value);
				}
			}
		}

		private bool JHOFEDPGOGP => DCFFMDIAIEE.ACCEEHOHPCG != null;

		public uint GOOBACAAFPH
		{
			get
			{
				if (!JHOFEDPGOGP)
				{
					return 0u;
				}
				return DCFFMDIAIEE.ACCEEHOHPCG();
			}
			set
			{
				if (DCFFMDIAIEE.HPBAHKMOOBJ != null)
				{
					DCFFMDIAIEE.HPBAHKMOOBJ(value);
				}
			}
		}

		public LPMKMFHAMKM(PJDBODEGLEI AJNPHCGIAKE)
		{
			DCFFMDIAIEE = AJNPHCGIAKE;
		}
	}

	private const string BJHCINKIEBB = "调试日志开关";

	private List<LPMKMFHAMKM> MPDKDKGDONF;

	private string DJFLDIGDAMB => "开启中 " + ENNDLHAAIPE.EJNOIODOMGB() + " / " + ENNDLHAAIPE.KHHBDHEBPDJ.Count + " 个通道";

	private void OnEnable()
	{
		MPDKDKGDONF = new List<LPMKMFHAMKM>();
		foreach (PJDBODEGLEI item in ENNDLHAAIPE.KHHBDHEBPDJ)
		{
			MPDKDKGDONF.Add(new LPMKMFHAMKM(item));
		}
	}

	private void FDHDFOGGAJI()
	{
		ENNDLHAAIPE.APIDCEICECN();
		LoggerHelper.Info("[日志开关] 全部通道主闸已关闭");
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void HIBMAIGCEON()
	{
		ENNDLHAAIPE.JJCAICPEMFB();
		LoggerHelper.Info("[日志开关] 全部通道已恢复设计默认值,当前开启 " + ENNDLHAAIPE.EJNOIODOMGB() + " 个");
	}

	public override string NFOHNMBCPAM()
	{
		return "调试日志开关";
	}
}
