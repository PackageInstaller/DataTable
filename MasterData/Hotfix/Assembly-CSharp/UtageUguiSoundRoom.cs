using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiSoundRoom")]
public class UtageUguiSoundRoom : UguiView
{
	[CompilerGenerated]
	private sealed class BNOIJFAAAHE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiSoundRoom _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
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
				if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BNOIJFAAAHE(int _003C_003E1__state)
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
			UtageUguiSoundRoom utageUguiSoundRoom = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (utageUguiSoundRoom.AFCNKFAELJK.IsWaitBootLoading)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			utageUguiSoundRoom.CBLCNGMBOAK = utageUguiSoundRoom.AFCNKFAELJK.DataManager.SettingDataManager.SoundSetting.GetSoundRoomList();
			utageUguiSoundRoom.listView.CreateItems(utageUguiSoundRoom.CBLCNGMBOAK.Count, utageUguiSoundRoom.DNBMOBLPPLB);
			utageUguiSoundRoom.PKMOINEKCNC = true;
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

	[CompilerGenerated]
	private sealed class LOKACBPNCDI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UtageUguiSoundRoom _003C_003E4__this;

		public string path;

		private AssetFile _003Cfile_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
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
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LOKACBPNCDI(int _003C_003E1__state)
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
			UtageUguiSoundRoom utageUguiSoundRoom = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				utageUguiSoundRoom.EIEKBGGHMEA = true;
				_003Cfile_003E5__2 = AssetFileManager.Load(path, utageUguiSoundRoom);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (!_003Cfile_003E5__2.IsLoadEnd)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			utageUguiSoundRoom.AFCNKFAELJK.SoundManager.PlayBgm(_003Cfile_003E5__2);
			_003Cfile_003E5__2.Unuse(utageUguiSoundRoom);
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
	protected UtageUguiGallery gallery;

	public UguiListView listView;

	protected List<AdvSoundSettingData> CBLCNGMBOAK = new List<AdvSoundSettingData>();

	[SerializeField]
	protected AdvEngine engine;

	protected bool PKMOINEKCNC;

	protected bool EIEKBGGHMEA;

	public UtageUguiGallery DKFILPAFHHD => LHNGKALMHLN.ENMIJANAJOB(this, ref gallery);

	public AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	protected virtual void DNBMOBLPPLB(GameObject PJIBLJBPEAO, int JFDBEBMJNEE)
	{
		UtageUguiSoundRoomItem component = PJIBLJBPEAO.GetComponent<UtageUguiSoundRoomItem>();
		AdvSoundSettingData dMLAAAJAFLL = CBLCNGMBOAK.get_Item(JFDBEBMJNEE);
		component.LPGHBBNLIFA(dMLAAAJAFLL, EEADMCGNGEA, JFDBEBMJNEE);
	}

	protected virtual void Update()
	{
		if (PKMOINEKCNC && InputUtil.IsMouseRightButtonDown())
		{
			DKFILPAFHHD.Back();
		}
	}

	protected virtual void EEADMCGNGEA(UtageUguiSoundRoomItem OIAPNLFMIFI)
	{
		AdvSoundSettingData advSoundSettingData = OIAPNLFMIFI.MDOEPDEILIN;
		string lJOKKHADJFE = AFCNKFAELJK.DataManager.SettingDataManager.SoundSetting.LabelToFilePath(advSoundSettingData.Key, SoundType.Bgm);
		StartCoroutine(NAOLPOOHDBK(lJOKKHADJFE));
	}

	protected virtual void EBEDBEBLEND()
	{
		PKMOINEKCNC = false;
		EIEKBGGHMEA = false;
		listView.ClearItems();
		StartCoroutine(HJFHKCIKDHG());
	}

	protected virtual void FALCDMCOLAO()
	{
		PKMOINEKCNC = false;
		listView.ClearItems();
		if (EIEKBGGHMEA)
		{
			AFCNKFAELJK.SoundManager.StopAll(0.2f, 0f);
		}
		EIEKBGGHMEA = false;
	}

	[IteratorStateMachine(typeof(BNOIJFAAAHE))]
	protected virtual IEnumerator HJFHKCIKDHG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BNOIJFAAAHE(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(LOKACBPNCDI))]
	protected virtual IEnumerator NAOLPOOHDBK(string LJOKKHADJFE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LOKACBPNCDI(0)
		{
			_003C_003E4__this = this,
			path = LJOKKHADJFE
		};
	}
}
