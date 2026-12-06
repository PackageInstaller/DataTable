using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class StaticAssetFile : AssetFileBase
{
	[CompilerGenerated]
	private sealed class _003CLoadAsync_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Action onComplete;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAE*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAE*/;
			}
		}

		[DebuggerHidden]
		public _003CLoadAsync_003Ed__6(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			onComplete();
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

	public StaticAsset Asset { get; protected set; }

	public StaticAssetFile(StaticAsset asset, AssetFileManager mangager, AssetFileInfo fileInfo, IAssetFileSettingData settingData)
		: base(mangager, fileInfo, settingData)
	{
		Asset = asset;
		Text = Asset.Asset as TextAsset;
		Texture = Asset.Asset as Texture2D;
		Sound = Asset.Asset as AudioClip;
		UnityObject = Asset.Asset;
		IsLoadEnd = true;
		IgnoreUnload = true;
		if (Texture != null)
		{
			FileType = AssetFileType.Texture;
		}
		else if (Sound != null)
		{
			FileType = AssetFileType.Sound;
		}
		else if (UnityObject != null)
		{
			FileType = AssetFileType.UnityObject;
		}
	}

	public override bool CheckCacheOrLocal()
	{
		return true;
	}

	[IteratorStateMachine(typeof(_003CLoadAsync_003Ed__6))]
	public override IEnumerator LoadAsync(Action onComplete, Action onFailed)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CLoadAsync_003Ed__6(0)
		{
			onComplete = onComplete
		};
	}

	public override void Unload(bool all = true)
	{
	}
}
