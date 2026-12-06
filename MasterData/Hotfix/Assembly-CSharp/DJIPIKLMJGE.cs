using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using HT.Framework;
using UnityEngine;

public class DJIPIKLMJGE : MCKDKOLAOEB.ANINKHPPHEN
{
	[CompilerGenerated]
	private sealed class MBHNBCICHBL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private string _003Cpath_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(/*Error near IL_0003: Stack underflow*/ << unchecked((int)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)checked((short)(/*Error near IL_0003: Stack underflow*/ << unchecked((int)/*Error near IL_0003: Stack underflow*/))))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MBHNBCICHBL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cpath_003E5__2 = null;
				_003Cpath_003E5__2 = Application.persistentDataPath + "/ScreenShots/";
				if (!string.IsNullOrEmpty(_003Cpath_003E5__2))
				{
					_003C_003E2__current = CPGDEPAHGBP.BBMJEPKMCLM();
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (!Directory.Exists(_003Cpath_003E5__2))
				{
					Directory.CreateDirectory(_003Cpath_003E5__2);
				}
				Texture2D texture2D = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, mipChain: false);
				texture2D.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
				texture2D.Apply();
				string text = "ScreenShotImage_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".png";
				File.WriteAllBytes(bytes: texture2D.EncodeToPNG(), path: _003Cpath_003E5__2 + text);
				Gf2DebugManager.ANGLPNEHDMB(texture2D);
				break;
			}
			case 2:
				_003C_003E1__state = -1;
				break;
			}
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

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(IBBCCIFKNNG("Screen") + " " + IBBCCIFKNNG("Information"), GUILayout.Height(20f));
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical("Box", GUILayout.Height(250f), GUILayout.Height(275f));
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("DPI"), Screen.dpi));
		GUILayout.Label(string.Format("{0}: {1} x {2}", IBBCCIFKNNG("Resolution"), Screen.width, Screen.height));
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Device Resolution"), Screen.currentResolution));
		GUILayout.Label(IBBCCIFKNNG("Device Sleep") + ": " + ((Screen.sleepTimeout == -1) ? IBBCCIFKNNG("Never Sleep") : IBBCCIFKNNG("System Setting")));
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(IBBCCIFKNNG("Device Sleep"), GUILayout.Height(20f)))
		{
			if (Screen.sleepTimeout == -1)
			{
				Screen.sleepTimeout = -2;
			}
			else
			{
				Screen.sleepTimeout = -1;
			}
		}
		if (GUILayout.Button(IBBCCIFKNNG("Screen Capture"), GUILayout.Height(20f)))
		{
			Gf2DebugManager.NEHNHKGKEHF.StartCoroutine(NDGMLGNLLHB());
		}
		if (GUILayout.Button(IBBCCIFKNNG("Full Screen"), GUILayout.Height(20f)))
		{
			Screen.SetResolution(Screen.currentResolution.width, Screen.currentResolution.height, !Screen.fullScreen);
		}
		GUILayout.EndHorizontal();
	}

	public DJIPIKLMJGE(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		/*Error: Read out of bounds.*/;
	}

	[IteratorStateMachine(typeof(MBHNBCICHBL))]
	private IEnumerator NDGMLGNLLHB()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MBHNBCICHBL(0);
	}
}
