using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiCgGallery")]
public class UtageUguiCgGallery : UguiView
{
	[CompilerGenerated]
	private sealed class CNOBBEOJJFF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiCgGallery _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public CNOBBEOJJFF(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			UtageUguiCgGallery utageUguiCgGallery = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				utageUguiCgGallery.PKMOINEKCNC = false;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (utageUguiCgGallery.AFCNKFAELJK.IsWaitBootLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			utageUguiCgGallery.categoryGridPage.Init(utageUguiCgGallery.AFCNKFAELJK.DataManager.SettingDataManager.TextureSetting.CreateCgGalleryCategoryList().ToArray(), utageUguiCgGallery.ABCNBFNAELL);
			utageUguiCgGallery.PKMOINEKCNC = true;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[SerializeField]
	private UtageUguiGallery gallery;

	public UtageUguiCgGalleryViewer CgView;

	[FormerlySerializedAs("categoryGirdPage")]
	public UguiCategoryGridPage categoryGridPage;

	private List<AdvCgGalleryData> CBLCNGMBOAK = new List<AdvCgGalleryData>();

	[SerializeField]
	private AdvEngine engine;

	protected bool PKMOINEKCNC;

	public UtageUguiGallery DKFILPAFHHD => LHNGKALMHLN.ENMIJANAJOB(this, ref gallery);

	public AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	[IteratorStateMachine(typeof(CNOBBEOJJFF))]
	protected virtual IEnumerator HJFHKCIKDHG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new CNOBBEOJJFF(0)
		{
			_003C_003E4__this = this
		};
	}

	protected virtual void HONDOEGBPHO(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		AdvCgGalleryData dMLAAAJAFLL = CBLCNGMBOAK.get_Item(JFDBEBMJNEE);
		PJIBLJBPEAO.GetComponent<UtageUguiCgGalleryItem>().LPGHBBNLIFA(dMLAAAJAFLL, EEADMCGNGEA);
	}

	protected virtual void EBEDBEBLEND()
	{
		StartCoroutine(HJFHKCIKDHG());
	}

	protected virtual void ABCNBFNAELL(UguiCategoryGridPage PJCDDOENGKC)
	{
		CBLCNGMBOAK = AFCNKFAELJK.DataManager.SettingDataManager.TextureSetting.CreateCgGalleryList(AFCNKFAELJK.SystemSaveData.GalleryData, PJCDDOENGKC.CurrentCategory);
		PJCDDOENGKC.OpenCurrentCategory(CBLCNGMBOAK.Count, HONDOEGBPHO);
	}

	protected virtual void FALCDMCOLAO()
	{
		categoryGridPage.Clear();
	}

	protected virtual void Update()
	{
		if (PKMOINEKCNC && InputUtil.IsMouseRightButtonDown())
		{
			DKFILPAFHHD.Back();
		}
	}

	protected virtual void EEADMCGNGEA(UtageUguiCgGalleryItem OIAPNLFMIFI)
	{
		CgView.Open(OIAPNLFMIFI.MDOEPDEILIN);
	}
}
