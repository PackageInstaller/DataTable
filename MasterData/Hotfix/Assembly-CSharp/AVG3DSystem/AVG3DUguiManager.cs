using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AVG3DSystem;

public class AVG3DUguiManager : MonoBehaviour
{
	public enum OFJFAOGFNBD
	{
		Default,
		Backlog,
		HideMessageWindow
	}

	public enum LAKABAJICPP
	{
		Normal,
		Timeline
	}

	[CompilerGenerated]
	private sealed class NMBHPFFFFCK
	{
		public AVG3DUguiManager _003C_003E4__this;

		public OFJFAOGFNBD newStatus;

		internal void BMAOHOGOEOD()
		{
			_003C_003E4__this.INCLJPEMGOC = false;
			if (_003C_003E4__this.selection != null)
			{
				_003C_003E4__this.selection.ENGADFKMDHK();
			}
			if (_003C_003E4__this.sideOptionSelection != null)
			{
				_003C_003E4__this.sideOptionSelection.ENGADFKMDHK();
			}
			if (_003C_003E4__this.interactiveSelection != null)
			{
				_003C_003E4__this.interactiveSelection.ENGADFKMDHK();
			}
			if (_003C_003E4__this.cafeTalkSelection != null)
			{
				_003C_003E4__this.cafeTalkSelection.ENGADFKMDHK();
			}
			if (_003C_003E4__this.backLog != null)
			{
				_003C_003E4__this.backLog.ENGADFKMDHK();
			}
			_003C_003E4__this.DMDCACPDDHA.ENGADFKMDHK();
			if (newStatus == OFJFAOGFNBD.Default)
			{
				_003C_003E4__this.DMDCACPDDHA.PGGIPMNNIKI();
				if (_003C_003E4__this.selection != null)
				{
					_003C_003E4__this.selection.PGGIPMNNIKI();
				}
				if (_003C_003E4__this.sideOptionSelection != null)
				{
					_003C_003E4__this.sideOptionSelection.PGGIPMNNIKI();
				}
				if (_003C_003E4__this.interactiveSelection != null)
				{
					_003C_003E4__this.interactiveSelection.PGGIPMNNIKI();
				}
				if (_003C_003E4__this.cafeTalkSelection != null)
				{
					_003C_003E4__this.cafeTalkSelection.PGGIPMNNIKI();
				}
				if (_003C_003E4__this.backLog != null)
				{
					_003C_003E4__this.backLog.ENGADFKMDHK();
				}
				_003C_003E4__this.engine.BOMPOBOAJCD();
				_003C_003E4__this.engine.AKCBLNDDJFG();
			}
			else if (newStatus == OFJFAOGFNBD.HideMessageWindow)
			{
				if (_003C_003E4__this.engine.AKFBPHIKGDJ.LOBBBCCNBKF)
				{
					_003C_003E4__this.engine.ECPIINKIICN();
				}
				else
				{
					_003C_003E4__this.engine.BOMPOBOAJCD();
				}
			}
		}

		public NMBHPFFFFCK()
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

	public Dictionary<IIHAPHKNLBJ, string> UIType2WindowName = new Dictionary<IIHAPHKNLBJ, string>
	{
		{
			IIHAPHKNLBJ.Default,
			"AVG3DPanel"
		},
		{
			IIHAPHKNLBJ.BlackScreen,
			"AVG3DBlackText"
		},
		{
			IIHAPHKNLBJ.TwoPeopleInteraction,
			"LobbyPlotAvgPanel"
		},
		{
			IIHAPHKNLBJ.ASMR,
			"LobbyPlotAvgPanel"
		},
		{
			IIHAPHKNLBJ.NoText,
			""
		},
		{
			IIHAPHKNLBJ.BlackScreenProgress,
			"LobbyLoadingSPanel"
		},
		{
			IIHAPHKNLBJ.WeddingDressFinish,
			"LobbySkinWeddingDressFinishDialog"
		}
	};

	[SerializeField]
	protected AVG3DEngine engine;

	protected OFJFAOGFNBD PKLHLHFFCLD;

	[CompilerGenerated]
	private bool HBKEBFMJAMC__BackingField;

	[SerializeField]
	protected AVG3DUguiSelectionManager selection;

	[SerializeField]
	protected AVG3DUguiSideOptionSelectionManager sideOptionSelection;

	[SerializeField]
	protected AVG3DUguiInteractiveSelectionManager interactiveSelection;

	[SerializeField]
	protected AVG3DUguiCafeTalkSelectionManager cafeTalkSelection;

	[SerializeField]
	protected AVG3DUguiBackLogCtrl backLog;

	[CompilerGenerated]
	private float IEOEDCGMKHC__BackingField;

	[CompilerGenerated]
	private GJKELFNADJN.BFIKAEIDBMH KNMHPEFBOIN__BackingField;

	[CompilerGenerated]
	private bool KIEBHAGIKBA__BackingField;

	private bool INCLJPEMGOC;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public virtual OFJFAOGFNBD OFCHBADIANN
	{
		get
		{
			return PKLHLHFFCLD;
		}
		set
		{
			if (PKLHLHFFCLD != value && !INCLJPEMGOC)
			{
				CBJOGHBKAEC(value);
			}
		}
	}

	public bool JPHPDBJFEHG
	{
		[CompilerGenerated]
		get
		{
			return HBKEBFMJAMC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBKEBFMJAMC__BackingField = value;
		}
	}

	public AVG3DUguiMessageWindowManager DMDCACPDDHA => AFCNKFAELJK.MGBOHCMHCOJ.MMGNBJNAAKL;

	public float NANAJEAKAKP
	{
		[CompilerGenerated]
		get
		{
			return IEOEDCGMKHC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IEOEDCGMKHC__BackingField = value;
		}
	}

	public GJKELFNADJN.BFIKAEIDBMH NKKFKONBHFF
	{
		[CompilerGenerated]
		get
		{
			return KNMHPEFBOIN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KNMHPEFBOIN__BackingField = value;
		}
	}

	public virtual bool ILIAOPELLPH
	{
		[CompilerGenerated]
		get
		{
			return KIEBHAGIKBA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIEBHAGIKBA__BackingField = value;
		}
	}

	public virtual void IOKLMPJNDNL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -73;
		/*Error near IL_0004: Unknown opcode: 0xFE38*/;
	}

	protected virtual void Update()
	{
		if (engine.Paused)
		{
			return;
		}
		bool flag = LKAIIFMLDBO.FKOIJCEJIOB() || LKAIIFMLDBO.CADAOAJDDML();
		if (flag && !AFCNKFAELJK.AKFBPHIKGDJ.CDMFIAJFILN && OFCHBADIANN != OFJFAOGFNBD.HideMessageWindow)
		{
			return;
		}
		if (OFCHBADIANN != OFJFAOGFNBD.Default)
		{
			_ = 1;
			return;
		}
		if (ILIAOPELLPH)
		{
			AFCNKFAELJK.HFHHKHIGFJG.ILLEHGEPANM();
		}
		if (ILIAOPELLPH || AFCNKFAELJK.DKNAPGFFHBI.LKICGFNEPOE)
		{
			if (flag)
			{
				AFCNKFAELJK.HFHHKHIGFJG.IMDDCDJCNMI();
				JPHPDBJFEHG = true;
			}
		}
		else if (flag)
		{
			JPHPDBJFEHG = false;
		}
	}

	public virtual void OnInput(BaseEventData DMLAAAJAFLL = null)
	{
		switch (OFCHBADIANN)
		{
		case OFJFAOGFNBD.HideMessageWindow:
			OFCHBADIANN = OFJFAOGFNBD.Default;
			break;
		case OFJFAOGFNBD.Default:
			OFCHBADIANN = OFJFAOGFNBD.Default;
			if (ILIAOPELLPH)
			{
				AFCNKFAELJK.HFHHKHIGFJG.IMDDCDJCNMI();
			}
			if (DMLAAAJAFLL != null && DMLAAAJAFLL is PointerEventData)
			{
				JPHPDBJFEHG = true;
			}
			break;
		case OFJFAOGFNBD.Backlog:
			break;
		}
	}

	protected void CBJOGHBKAEC(OFJFAOGFNBD BMIPMKCIHPM)
	{
		NMBHPFFFFCK CS_0024_003C_003E8__locals34 = new NMBHPFFFFCK();
		CS_0024_003C_003E8__locals34._003C_003E4__this = this;
		CS_0024_003C_003E8__locals34.newStatus = BMIPMKCIHPM;
		switch (CS_0024_003C_003E8__locals34.newStatus)
		{
		case OFJFAOGFNBD.Backlog:
			if (backLog == null)
			{
				return;
			}
			DMDCACPDDHA.ENGADFKMDHK();
			if (selection != null)
			{
				selection.ENGADFKMDHK();
			}
			if (sideOptionSelection != null)
			{
				sideOptionSelection.ENGADFKMDHK();
			}
			if (interactiveSelection != null)
			{
				interactiveSelection.ENGADFKMDHK();
			}
			if (cafeTalkSelection != null)
			{
				cafeTalkSelection.ENGADFKMDHK();
			}
			if (backLog != null)
			{
				backLog.PGGIPMNNIKI();
			}
			break;
		case OFJFAOGFNBD.HideMessageWindow:
			_ = AFCNKFAELJK.HFHHKHIGFJG.CLHDGOPDAPO;
			INCLJPEMGOC = true;
			if (selection != null)
			{
				selection.JFDGPGHLCKL();
			}
			if (sideOptionSelection != null)
			{
				sideOptionSelection.JFDGPGHLCKL();
			}
			if (interactiveSelection != null)
			{
				interactiveSelection.JFDGPGHLCKL();
			}
			if (cafeTalkSelection != null)
			{
				cafeTalkSelection.JFDGPGHLCKL();
			}
			AFCNKFAELJK.MGBOHCMHCOJ.EBHJKJACFCB.JFDGPGHLCKL(() =>
			{
				CS_0024_003C_003E8__locals34._003C_003E4__this.INCLJPEMGOC = false;
				if (CS_0024_003C_003E8__locals34._003C_003E4__this.selection != null)
				{
					CS_0024_003C_003E8__locals34._003C_003E4__this.selection.ENGADFKMDHK();
				}
				if (CS_0024_003C_003E8__locals34._003C_003E4__this.sideOptionSelection != null)
				{
					CS_0024_003C_003E8__locals34._003C_003E4__this.sideOptionSelection.ENGADFKMDHK();
				}
				if (CS_0024_003C_003E8__locals34._003C_003E4__this.interactiveSelection != null)
				{
					CS_0024_003C_003E8__locals34._003C_003E4__this.interactiveSelection.ENGADFKMDHK();
				}
				if (CS_0024_003C_003E8__locals34._003C_003E4__this.cafeTalkSelection != null)
				{
					CS_0024_003C_003E8__locals34._003C_003E4__this.cafeTalkSelection.ENGADFKMDHK();
				}
				if (CS_0024_003C_003E8__locals34._003C_003E4__this.backLog != null)
				{
					CS_0024_003C_003E8__locals34._003C_003E4__this.backLog.ENGADFKMDHK();
				}
				CS_0024_003C_003E8__locals34._003C_003E4__this.DMDCACPDDHA.ENGADFKMDHK();
				if (CS_0024_003C_003E8__locals34.newStatus == OFJFAOGFNBD.Default)
				{
					CS_0024_003C_003E8__locals34._003C_003E4__this.DMDCACPDDHA.PGGIPMNNIKI();
					if (CS_0024_003C_003E8__locals34._003C_003E4__this.selection != null)
					{
						CS_0024_003C_003E8__locals34._003C_003E4__this.selection.PGGIPMNNIKI();
					}
					if (CS_0024_003C_003E8__locals34._003C_003E4__this.sideOptionSelection != null)
					{
						CS_0024_003C_003E8__locals34._003C_003E4__this.sideOptionSelection.PGGIPMNNIKI();
					}
					if (CS_0024_003C_003E8__locals34._003C_003E4__this.interactiveSelection != null)
					{
						CS_0024_003C_003E8__locals34._003C_003E4__this.interactiveSelection.PGGIPMNNIKI();
					}
					if (CS_0024_003C_003E8__locals34._003C_003E4__this.cafeTalkSelection != null)
					{
						CS_0024_003C_003E8__locals34._003C_003E4__this.cafeTalkSelection.PGGIPMNNIKI();
					}
					if (CS_0024_003C_003E8__locals34._003C_003E4__this.backLog != null)
					{
						CS_0024_003C_003E8__locals34._003C_003E4__this.backLog.ENGADFKMDHK();
					}
					CS_0024_003C_003E8__locals34._003C_003E4__this.engine.BOMPOBOAJCD();
					CS_0024_003C_003E8__locals34._003C_003E4__this.engine.AKCBLNDDJFG();
				}
				else if (CS_0024_003C_003E8__locals34.newStatus == OFJFAOGFNBD.HideMessageWindow)
				{
					if (CS_0024_003C_003E8__locals34._003C_003E4__this.engine.AKFBPHIKGDJ.LOBBBCCNBKF)
					{
						CS_0024_003C_003E8__locals34._003C_003E4__this.engine.ECPIINKIICN();
					}
					else
					{
						CS_0024_003C_003E8__locals34._003C_003E4__this.engine.BOMPOBOAJCD();
					}
				}
			});
			break;
		case OFJFAOGFNBD.Default:
			DMDCACPDDHA.PGGIPMNNIKI();
			if (selection != null)
			{
				selection.PGGIPMNNIKI();
			}
			if (sideOptionSelection != null)
			{
				sideOptionSelection.PGGIPMNNIKI();
			}
			if (interactiveSelection != null)
			{
				interactiveSelection.PGGIPMNNIKI();
			}
			if (cafeTalkSelection != null)
			{
				cafeTalkSelection.PGGIPMNNIKI();
			}
			if (backLog != null)
			{
				backLog.ENGADFKMDHK();
			}
			engine.BOMPOBOAJCD();
			engine.AKCBLNDDJFG();
			break;
		}
		PKLHLHFFCLD = CS_0024_003C_003E8__locals34.newStatus;
	}

	public virtual void PHKNECEDHDE()
	{
		ILIAOPELLPH = true;
	}

	public void PGGIPMNNIKI()
	{
		gameObject.SetActive(value: true);
		CBJOGHBKAEC(OFJFAOGFNBD.Default);
	}

	public void NIJCKENBIHJ()
	{
		gameObject.SetActive(value: false);
		DMDCACPDDHA.NIJCKENBIHJ();
		if (selection != null)
		{
			selection.ENGADFKMDHK();
		}
		if (sideOptionSelection != null)
		{
			sideOptionSelection.ENGADFKMDHK();
		}
		if (interactiveSelection != null)
		{
			interactiveSelection.ENGADFKMDHK();
		}
		if (cafeTalkSelection != null)
		{
			cafeTalkSelection.ENGADFKMDHK();
		}
		if (backLog != null)
		{
			backLog.NIJCKENBIHJ();
		}
		INCLJPEMGOC = false;
	}

	public virtual void BOOANDLFHCI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -73;
		/*Error near IL_0004: Unknown opcode: 0xFE38*/;
	}

	internal void HEAHGBMBIPL()
	{
		if (AFCNKFAELJK.MGBOHCMHCOJ != null && AFCNKFAELJK.MGBOHCMHCOJ.EBHJKJACFCB != null && AFCNKFAELJK.MGBOHCMHCOJ.EBHJKJACFCB.DMDCACPDDHA != null)
		{
			AFCNKFAELJK.MGBOHCMHCOJ.EBHJKJACFCB.DMDCACPDDHA.FANBMNGPLKC();
		}
	}

	public virtual void LPEGGCCNIFM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -73;
		/*Error near IL_0004: Unknown opcode: 0xFE38*/;
	}

	public virtual void JCFOHGPFPIK(BaseEventData DMLAAAJAFLL)
	{
		if ((DMLAAAJAFLL == null || !(DMLAAAJAFLL is PointerEventData) || (DMLAAAJAFLL as PointerEventData).button == PointerEventData.InputButton.Left) && (AFCNKFAELJK.AKFBPHIKGDJ.CDMFIAJFILN || OFCHBADIANN == OFJFAOGFNBD.HideMessageWindow))
		{
			OnInput(DMLAAAJAFLL);
		}
	}

	public virtual void OKHCLLMCOJD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = -73;
		/*Error near IL_0004: Unknown opcode: 0xFE38*/;
	}

	protected virtual void LateUpdate()
	{
		KJKOIOIOPPG();
	}

	internal void JNGEEGEOFCI()
	{
		if (AFCNKFAELJK.MGBOHCMHCOJ != null && AFCNKFAELJK.MGBOHCMHCOJ.EBHJKJACFCB != null && AFCNKFAELJK.MGBOHCMHCOJ.EBHJKJACFCB.DMDCACPDDHA != null)
		{
			AFCNKFAELJK.MGBOHCMHCOJ.EBHJKJACFCB.DMDCACPDDHA.EKELMLFAEFL();
		}
	}

	public virtual void KJKOIOIOPPG()
	{
		JPHPDBJFEHG = false;
	}

	public void ENGADFKMDHK()
	{
		gameObject.SetActive(value: false);
		DMDCACPDDHA.ENGADFKMDHK();
		if (selection != null)
		{
			selection.ENGADFKMDHK();
		}
		if (sideOptionSelection != null)
		{
			sideOptionSelection.ENGADFKMDHK();
		}
		if (interactiveSelection != null)
		{
			interactiveSelection.ENGADFKMDHK();
		}
		if (cafeTalkSelection != null)
		{
			cafeTalkSelection.ENGADFKMDHK();
		}
		if (backLog != null)
		{
			backLog.ENGADFKMDHK();
		}
	}
}
