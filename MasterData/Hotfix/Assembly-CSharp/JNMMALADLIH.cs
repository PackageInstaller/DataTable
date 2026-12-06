using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JNMMALADLIH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class MEBLLGKIAFG
	{
		public IIPNIKLEMEM missionData;

		public JNMMALADLIH _003C_003E4__this;

		internal void LOLAHEANDMD()
		{
			_003C_003E4__this.NMNJDLLBGNH(missionData.IHCHOJFOAAJ);
		}

		public MEBLLGKIAFG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class IMPKKCIKIMP
	{
		public uint missionId;

		internal void CGMDOAGIAOM(int errorCode)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Unknown opcode: 0xCD*/;
		}

		public IMPKKCIKIMP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void OLNFAICIFLL(int errorCode)
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Unknown opcode: 0xCD*/;
		}
	}

	public new static void OBBAHOMKLNP()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIMonopolyGMSelectMapPanel, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}

	protected override void FAGHHFMMNLH()
	{
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<Button>("mBtn_Back").OFGHPEHAJFA(OBBAHOMKLNP);
		RectTransform rectTransform = component.GMBACJEEACH<RectTransform>("mTrans_MapRoot");
		RectTransform rectTransform2 = component.GMBACJEEACH<RectTransform>("mTrans_MapTemplate");
		CFNPIGDOKGH dataById = LKPKEOCIFAI.BGIMNOLNDIB.GetDataById(1004L);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			MEBLLGKIAFG CS_0024_003C_003E8__locals5 = new MEBLLGKIAFG();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			Transform transform = null;
			transform = ((i >= rectTransform.childCount) ? Object.Instantiate(rectTransform2.gameObject, rectTransform, worldPositionStays: false).transform : rectTransform.GetChild(i));
			transform.gameObject.SetActive(value: true);
			CS_0024_003C_003E8__locals5.missionData = LKPKEOCIFAI.JLMCEBIPGDF.GetDataById(dataById.BJHIGAPDGBP[i]);
			transform.GetComponentInChildren<Text>().text = CS_0024_003C_003E8__locals5.missionData.BJHIGAPDGBP.ToString();
			Button component2 = transform.GetComponent<Button>();
			if (component2 != null)
			{
				component2.OFGHPEHAJFA(() =>
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.NMNJDLLBGNH(CS_0024_003C_003E8__locals5.missionData.IHCHOJFOAAJ);
				});
			}
		}
	}

	public JNMMALADLIH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void NMNJDLLBGNH(uint EMOAEIIAJCD)
	{
		IMPKKCIKIMP CS_0024_003C_003E8__locals4 = new IMPKKCIKIMP();
		CS_0024_003C_003E8__locals4.missionId = EMOAEIIAJCD;
		uint dOHNFJGIJDP = 201u;
		uint num = Singleton<HNODGCDADKL>.Instance.NJCICACOCNL();
		if (num != 0 && num == CS_0024_003C_003E8__locals4.missionId)
		{
			Singleton<HNODGCDADKL>.Instance.DLFIBHJKLPK((int errorCode) =>
			{
				if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0005: Unknown opcode: 0xCD*/;
			});
			return;
		}
		if (num != 0 && num != CS_0024_003C_003E8__locals4.missionId)
		{
			Singleton<HNODGCDADKL>.Instance.GDPPBAEEPGB((int ret) =>
			{
				Singleton<HNODGCDADKL>.Instance.KCNDHEMDDEP(Singleton<HNODGCDADKL>.Instance.CALMBONCKAC);
			});
			return;
		}
		Singleton<HNODGCDADKL>.Instance.CPKCHBLHAGM(CS_0024_003C_003E8__locals4.missionId, dOHNFJGIJDP, (int errorCode) =>
		{
			if ((int)/*Error near IL_0005: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Unknown opcode: 0xCD*/;
		});
	}

	public static void PGGIPMNNIKI()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMonopolyGMSelectMapPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Watermark);
	}
}
