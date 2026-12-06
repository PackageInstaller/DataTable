using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectWrap : ScrollRect
{
	[CompilerGenerated]
	private sealed class CNBMMJIBOCC
	{
		public float normalizedY;

		public ScrollRectWrap _003C_003E4__this;

		public CNBMMJIBOCC()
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

		internal void EPBDJMEFDHK()
		{
			_003C_003E4__this.GMPBFHNIFGD = -1;
			_003C_003E4__this.HCFNMLPNLHF = -1;
			_003C_003E4__this.verticalNormalizedPosition = normalizedY;
			_003C_003E4__this.OBNJMEJBNJP = false;
			_003C_003E4__this.HNHDGDHGPNL(_003C_003E4__this.normalizedPosition);
			_003C_003E4__this.AEHCMPHHAPG();
		}
	}

	[CompilerGenerated]
	private sealed class BKACDOCEMEG
	{
		public float normalizedX;

		public ScrollRectWrap _003C_003E4__this;

		public BKACDOCEMEG()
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

		internal void NOAAEFEEABA()
		{
			_003C_003E4__this.GMPBFHNIFGD = -1;
			_003C_003E4__this.HCFNMLPNLHF = -1;
			_003C_003E4__this.horizontalNormalizedPosition = normalizedX;
			_003C_003E4__this.OBNJMEJBNJP = false;
			_003C_003E4__this.HNHDGDHGPNL(_003C_003E4__this.normalizedPosition);
			_003C_003E4__this.AEHCMPHHAPG();
		}
	}

	[CompilerGenerated]
	private bool CKFJLHEFAFB__BackingField;

	[CompilerGenerated]
	private bool COANFNILBLH__BackingField;

	[SerializeField]
	private float _verticalVelocity = 80f;

	[SerializeField]
	private float _horizontalVelocity = 80f;

	private bool OBNJMEJBNJP;

	private bool AELHMOPFAIG;

	private int GMPBFHNIFGD = -1;

	private int HCFNMLPNLHF = -1;

	private HorizontalOrVerticalLayoutGroup GOGLFGEMNCH;

	private Tweener EHKIOBOKOFN;

	private float LNNOHDICNKO;

	private float FOEMCOAFDGG;

	public bool JKJPIGNMGBG
	{
		[CompilerGenerated]
		get
		{
			return CKFJLHEFAFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CKFJLHEFAFB__BackingField = value;
		}
	}

	public bool HKMCLANNGJP
	{
		[CompilerGenerated]
		get
		{
			return COANFNILBLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			COANFNILBLH__BackingField = value;
		}
	}

	public int NKFICFEJFPB => HCFNMLPNLHF;

	public event Action<int> NAGKJHMEFBB;

	public event Action<int> CNDKJPPGIBJ;

	public event Action<PointerEventData> IPNFJFMDOMK;

	public event Action<PointerEventData> PMMPIGJLONJ;

	public void LBHHJPHBBEB(Transform OFMMBJAKPIN)
	{
		LBHHJPHBBEB(OFMMBJAKPIN.gameObject);
	}

	private void FPAHAPCPCBB()
	{
		EHKIOBOKOFN?.Kill();
		EHKIOBOKOFN = null;
	}

	[CompilerGenerated]
	private void NKOLGDJCJHK(float IMBDBDFDNLH)
	{
		horizontalNormalizedPosition = IMBDBDFDNLH;
	}

	public void LPGHBBNLIFA()
	{
		ScrollListChild component = content.GetComponent<ScrollListChild>();
		if ((bool)component)
		{
			LBHHJPHBBEB(component.childItem);
		}
	}

	private void AEHCMPHHAPG()
	{
		CNDKJPPGIBJ?.Invoke(HCFNMLPNLHF);
	}

	public override void OnScroll(PointerEventData DMLAAAJAFLL)
	{
		FPAHAPCPCBB();
		HKMCLANNGJP = DMLAAAJAFLL.IsScrolling();
		base.OnScroll(DMLAAAJAFLL);
	}

	protected override void OnDestroy()
	{
		onValueChanged.RemoveListener(HNHDGDHGPNL);
		base.OnDestroy();
	}

	public void BAKMEAMJNJG(int DAPLHMPBLLP, bool IBNEEGGFFAD, float MKLGCENPBKL = 0f)
	{
		if (vertical)
		{
			CNBMMJIBOCC CS_0024_003C_003E8__locals23 = new CNBMMJIBOCC();
			CS_0024_003C_003E8__locals23._003C_003E4__this = this;
			StopMovement();
			float y = content.sizeDelta.y;
			float num = (float)DAPLHMPBLLP * (GOGLFGEMNCH.spacing + LNNOHDICNKO);
			CS_0024_003C_003E8__locals23.normalizedY = 1f - num / y;
			CS_0024_003C_003E8__locals23.normalizedY = Mathf.Clamp01(CS_0024_003C_003E8__locals23.normalizedY);
			FPAHAPCPCBB();
			if (IBNEEGGFFAD)
			{
				float num2 = Math.Abs(CS_0024_003C_003E8__locals23.normalizedY - verticalNormalizedPosition) * content.sizeDelta.y;
				if (MKLGCENPBKL == 0f)
				{
					MKLGCENPBKL = num2 / _verticalVelocity;
				}
				OBNJMEJBNJP = true;
				EHKIOBOKOFN = FLDPHCBCHLC.HDHFAJCHJHK(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE6*/;
				}, (float IMBDBDFDNLH) =>
				{
					//IL_0004: Invalid comparison between Unknown and I4
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0006: Stack underflow*/ > -87)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error: End of method reached without returning.*/;
				}, CS_0024_003C_003E8__locals23.normalizedY, MKLGCENPBKL).OnComplete(() =>
				{
					CS_0024_003C_003E8__locals23._003C_003E4__this.GMPBFHNIFGD = -1;
					CS_0024_003C_003E8__locals23._003C_003E4__this.HCFNMLPNLHF = -1;
					CS_0024_003C_003E8__locals23._003C_003E4__this.verticalNormalizedPosition = CS_0024_003C_003E8__locals23.normalizedY;
					CS_0024_003C_003E8__locals23._003C_003E4__this.OBNJMEJBNJP = false;
					CS_0024_003C_003E8__locals23._003C_003E4__this.HNHDGDHGPNL(CS_0024_003C_003E8__locals23._003C_003E4__this.normalizedPosition);
					CS_0024_003C_003E8__locals23._003C_003E4__this.AEHCMPHHAPG();
				});
			}
			else
			{
				GMPBFHNIFGD = -1;
				HCFNMLPNLHF = -1;
				verticalNormalizedPosition = CS_0024_003C_003E8__locals23.normalizedY;
				OBNJMEJBNJP = false;
				HNHDGDHGPNL(normalizedPosition);
				AEHCMPHHAPG();
			}
		}
		else
		{
			if (!horizontal)
			{
				return;
			}
			BKACDOCEMEG CS_0024_003C_003E8__locals31 = new BKACDOCEMEG();
			CS_0024_003C_003E8__locals31._003C_003E4__this = this;
			StopMovement();
			float x = content.sizeDelta.x;
			float num3 = (float)DAPLHMPBLLP * (GOGLFGEMNCH.spacing + FOEMCOAFDGG);
			CS_0024_003C_003E8__locals31.normalizedX = num3 / x;
			CS_0024_003C_003E8__locals31.normalizedX = Mathf.Clamp01(CS_0024_003C_003E8__locals31.normalizedX);
			FPAHAPCPCBB();
			if (IBNEEGGFFAD)
			{
				float num4 = Math.Abs(CS_0024_003C_003E8__locals31.normalizedX - horizontalNormalizedPosition) * content.sizeDelta.x;
				if (MKLGCENPBKL == 0f)
				{
					MKLGCENPBKL = ((!(horizontalNormalizedPosition >= 0f) || !(horizontalNormalizedPosition <= 1f)) ? 0.3f : (num4 / _horizontalVelocity));
				}
				OBNJMEJBNJP = true;
				EHKIOBOKOFN = FLDPHCBCHLC.HDHFAJCHJHK(() =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xE5*/;
				}, (float IMBDBDFDNLH) =>
				{
					horizontalNormalizedPosition = IMBDBDFDNLH;
				}, CS_0024_003C_003E8__locals31.normalizedX, MKLGCENPBKL).OnComplete(() =>
				{
					CS_0024_003C_003E8__locals31._003C_003E4__this.GMPBFHNIFGD = -1;
					CS_0024_003C_003E8__locals31._003C_003E4__this.HCFNMLPNLHF = -1;
					CS_0024_003C_003E8__locals31._003C_003E4__this.horizontalNormalizedPosition = CS_0024_003C_003E8__locals31.normalizedX;
					CS_0024_003C_003E8__locals31._003C_003E4__this.OBNJMEJBNJP = false;
					CS_0024_003C_003E8__locals31._003C_003E4__this.HNHDGDHGPNL(CS_0024_003C_003E8__locals31._003C_003E4__this.normalizedPosition);
					CS_0024_003C_003E8__locals31._003C_003E4__this.AEHCMPHHAPG();
				});
			}
			else
			{
				GMPBFHNIFGD = -1;
				HCFNMLPNLHF = -1;
				horizontalNormalizedPosition = CS_0024_003C_003E8__locals31.normalizedX;
				OBNJMEJBNJP = false;
				HNHDGDHGPNL(normalizedPosition);
				AEHCMPHHAPG();
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		GOGLFGEMNCH = content.GetComponent<HorizontalOrVerticalLayoutGroup>();
		onValueChanged.AddListener(HNHDGDHGPNL);
	}

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		JKJPIGNMGBG = false;
		base.OnEndDrag(IKDKPBFGCLO);
		PMMPIGJLONJ?.Invoke(IKDKPBFGCLO);
	}

	private void HNHDGDHGPNL(Vector2 BLPHMCDJGKI)
	{
		int hCFNMLPNLHF = ((!vertical) ? ((int)Math.Floor((double)(BLPHMCDJGKI.x * content.sizeDelta.x / (GOGLFGEMNCH.spacing + FOEMCOAFDGG)) + 0.5)) : ((int)Math.Floor((double)((1f - BLPHMCDJGKI.y) * content.sizeDelta.y / (GOGLFGEMNCH.spacing + LNNOHDICNKO)) + 0.5)));
		GMPBFHNIFGD = HCFNMLPNLHF;
		HCFNMLPNLHF = hCFNMLPNLHF;
		if (GMPBFHNIFGD != HCFNMLPNLHF)
		{
			NAGKJHMEFBB?.Invoke(HCFNMLPNLHF);
		}
	}

	public void LPGHBBNLIFA(float EHDFFACMLLP, float FBKEMBJNJII = 0f)
	{
		LNNOHDICNKO = EHDFFACMLLP;
		FOEMCOAFDGG = FBKEMBJNJII;
	}

	private void Update()
	{
		if (vertical)
		{
			if (AELHMOPFAIG && !JKJPIGNMGBG && !HKMCLANNGJP && Math.Abs(velocity.y) < _verticalVelocity && !OBNJMEJBNJP)
			{
				AELHMOPFAIG = false;
				int dAPLHMPBLLP = (int)Math.Floor((double)((1f - verticalNormalizedPosition) * content.sizeDelta.y / (GOGLFGEMNCH.spacing + LNNOHDICNKO)) + 0.5);
				BAKMEAMJNJG(dAPLHMPBLLP, IBNEEGGFFAD: true);
			}
		}
		else if (horizontal && AELHMOPFAIG && !JKJPIGNMGBG && !HKMCLANNGJP && Math.Abs(velocity.x) < _horizontalVelocity && !OBNJMEJBNJP)
		{
			AELHMOPFAIG = false;
			int dAPLHMPBLLP2 = (int)Math.Floor((double)(horizontalNormalizedPosition * content.sizeDelta.x / (GOGLFGEMNCH.spacing + FOEMCOAFDGG)) + 0.5);
			BAKMEAMJNJG(dAPLHMPBLLP2, IBNEEGGFFAD: true);
		}
		if (HKMCLANNGJP)
		{
			HKMCLANNGJP = false;
			int dAPLHMPBLLP3 = 0;
			if (vertical)
			{
				dAPLHMPBLLP3 = (int)Math.Floor((double)((1f - verticalNormalizedPosition) * content.sizeDelta.y / (GOGLFGEMNCH.spacing + LNNOHDICNKO)) + 0.5);
			}
			else if (horizontal)
			{
				dAPLHMPBLLP3 = (int)Math.Floor((double)(horizontalNormalizedPosition * content.sizeDelta.x / (GOGLFGEMNCH.spacing + FOEMCOAFDGG)) + 0.5);
			}
			BAKMEAMJNJG(dAPLHMPBLLP3, IBNEEGGFFAD: true);
		}
	}

	public void LBHHJPHBBEB(GameObject PJIBLJBPEAO)
	{
		if (!PJIBLJBPEAO)
		{
			return;
		}
		LayoutElement component = PJIBLJBPEAO.GetComponent<LayoutElement>();
		if ((bool)component)
		{
			if (component.minHeight > 0f || component.minWidth > 0f)
			{
				LPGHBBNLIFA(component.minHeight, component.minWidth);
			}
			else
			{
				LPGHBBNLIFA(component.preferredHeight, component.preferredWidth);
			}
		}
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		FPAHAPCPCBB();
		JKJPIGNMGBG = true;
		AELHMOPFAIG = true;
		OBNJMEJBNJP = false;
		base.OnBeginDrag(IKDKPBFGCLO);
		IPNFJFMDOMK?.Invoke(IKDKPBFGCLO);
	}

	[CompilerGenerated]
	private float GJBEPMGOIKL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE6*/;
	}

	[CompilerGenerated]
	private float DFILMINJNNO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE5*/;
	}

	[CompilerGenerated]
	private void EBCHBINCCKN(float IMBDBDFDNLH)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ > -87)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
