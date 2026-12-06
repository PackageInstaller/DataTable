using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiSceneGallery")]
public class UtageUguiSceneGallery : UguiView
{
	[CompilerGenerated]
	private sealed class JKGPBBNHNLN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiSceneGallery _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCB*/;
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
				/*Error near IL_0002: Unknown opcode: 0xCB*/;
			}
		}

		[DebuggerHidden]
		public JKGPBBNHNLN(int _003C_003E1__state)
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
			UtageUguiSceneGallery utageUguiSceneGallery = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				utageUguiSceneGallery.PKMOINEKCNC = false;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (utageUguiSceneGallery.AFCNKFAELJK.IsWaitBootLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			utageUguiSceneGallery.categoryGridPage.Init(utageUguiSceneGallery.AFCNKFAELJK.DataManager.SettingDataManager.SceneGallerySetting.CreateCategoryList().ToArray(), utageUguiSceneGallery.ABCNBFNAELL);
			utageUguiSceneGallery.PKMOINEKCNC = true;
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

	[FormerlySerializedAs("categoryGirdPage")]
	public UguiCategoryGridPage categoryGridPage;

	public UtageUguiGallery gallery;

	public UtageUguiMainGame mainGame;

	[SerializeField]
	private AdvEngine engine;

	protected bool PKMOINEKCNC;

	protected List<AdvSceneGallerySettingData> CBLCNGMBOAK = new List<AdvSceneGallerySettingData>();

	public UtageUguiGallery DKFILPAFHHD => LHNGKALMHLN.ENMIJANAJOB(this, ref gallery);

	public AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	protected virtual void HONDOEGBPHO(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		AdvSceneGallerySettingData dMLAAAJAFLL = CBLCNGMBOAK.get_Item(JFDBEBMJNEE);
		PJIBLJBPEAO.GetComponent<UtageUguiSceneGalleryItem>().LPGHBBNLIFA(dMLAAAJAFLL, EEADMCGNGEA, AFCNKFAELJK.SystemSaveData);
	}

	protected virtual void ABCNBFNAELL(UguiCategoryGridPage PJCDDOENGKC)
	{
		CBLCNGMBOAK = AFCNKFAELJK.DataManager.SettingDataManager.SceneGallerySetting.CreateGalleryDataList(PJCDDOENGKC.CurrentCategory);
		PJCDDOENGKC.OpenCurrentCategory(CBLCNGMBOAK.Count, HONDOEGBPHO);
	}

	protected virtual void Update()
	{
		if (PKMOINEKCNC && InputUtil.IsMouseRightButtonDown())
		{
			DKFILPAFHHD.Back();
		}
	}

	protected virtual void EEADMCGNGEA(UtageUguiSceneGalleryItem OIAPNLFMIFI)
	{
		gallery.Close();
		mainGame.IEGBGGNPHOM(OIAPNLFMIFI.MDOEPDEILIN.ScenarioLabel);
	}

	protected virtual void OnEnable()
	{
		FALCDMCOLAO();
		EBEDBEBLEND();
	}

	protected virtual void FALCDMCOLAO()
	{
		categoryGridPage.Clear();
	}

	protected virtual void EBEDBEBLEND()
	{
		ChangeBgm();
		StartCoroutine(HJFHKCIKDHG());
	}

	[IteratorStateMachine(typeof(JKGPBBNHNLN))]
	protected virtual IEnumerator HJFHKCIKDHG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JKGPBBNHNLN(0)
		{
			_003C_003E4__this = this
		};
	}
}
