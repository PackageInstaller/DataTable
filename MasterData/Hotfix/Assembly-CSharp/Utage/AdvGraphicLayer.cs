using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public abstract class AdvGraphicLayer : MonoBehaviour, IAdvGraphicLayer
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public AdvGraphicObject obj;

		public AdvGraphicOperationArg arg;

		public AdvGraphicLayer _003C_003E4__this;

		public _003C_003Ec__DisplayClass33_0()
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

		internal void _003CDraw_003Eb__0()
		{
			if (_003C_003E4__this.SettingData.Name == "BgFrontForDoubleBg")
			{
				obj.Draw(arg, arg.GetSkippedFadeTime(_003C_003E4__this.Engine), arg.Delay, arg.OnComplete, arg.EaseType, drawParent: false);
				obj.CreateBlack();
			}
			else
			{
				obj.Draw(arg, arg.GetSkippedFadeTime(_003C_003E4__this.Engine), arg.Delay, arg.OnComplete, arg.EaseType);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_1
	{
		public AdvGraphicObject childObj;

		public _003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass33_1()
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

		internal void _003CDraw_003Eb__1()
		{
			CS_0024_003C_003E8__locals1.obj.Draw(CS_0024_003C_003E8__locals1.arg, CS_0024_003C_003E8__locals1.arg.GetSkippedFadeTime(CS_0024_003C_003E8__locals1._003C_003E4__this.Engine), CS_0024_003C_003E8__locals1.arg.Delay, CS_0024_003C_003E8__locals1.arg.OnComplete, CS_0024_003C_003E8__locals1.arg.EaseType);
			if (!childObj.Loader.IsLoading && CS_0024_003C_003E8__locals1.obj.TargetObject is AdvGraphicObjectCustom2DComm advGraphicObjectCustom2DComm)
			{
				advGraphicObjectCustom2DComm.SetParent();
			}
		}

		internal void _003CDraw_003Eb__2()
		{
			childObj.Draw(CS_0024_003C_003E8__locals1.arg, CS_0024_003C_003E8__locals1.arg.GetSkippedFadeTime(CS_0024_003C_003E8__locals1._003C_003E4__this.Engine), CS_0024_003C_003E8__locals1.arg.Delay, CS_0024_003C_003E8__locals1.arg.OnComplete, CS_0024_003C_003E8__locals1.arg.EaseType, drawParent: false);
			if (!CS_0024_003C_003E8__locals1.obj.Loader.IsLoading && CS_0024_003C_003E8__locals1.obj.TargetObject is AdvGraphicObjectCustom2DComm advGraphicObjectCustom2DComm)
			{
				advGraphicObjectCustom2DComm.SetParent();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CCoDelayOut_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AdvGraphicObject obj;

		public AdvGraphicLayer _003C_003E4__this;

		public float delay;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/+ unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				checked
				{
					if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/+ unchecked(/*Error near IL_0003: Stack underflow*/ / /*Error near IL_0003: Stack underflow*/))
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error: End of method reached without returning.*/;
				}
			}
		}

		[DebuggerHidden]
		public _003CCoDelayOut_003Ed__35(int _003C_003E1__state)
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
			AdvGraphicLayer advGraphicLayer = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (obj.FadeTimer.IsPlaying && obj.IsFadingOut)
				{
					goto IL_0061;
				}
				_003C_003E2__current = advGraphicLayer.Engine.Time.WaitForSeconds(delay);
				_003C_003E1__state = 2;
				return true;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0061;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0061:
				if (obj.FadeTimer.IsPlaying)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
			}
			if (obj != null)
			{
				obj.Clear();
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public Action onStart;

		public _003C_003Ec__DisplayClass39_0()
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

		internal void _003CChangeLayer_003Eb__0()
		{
			onStart?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass40_0
	{
		public AdvGraphicLayer _003C_003E4__this;

		public AdvGraphicObject obj;

		public Action onStart;

		public _003C_003Ec__DisplayClass40_0()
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

		internal void _003CFadeOut_003Eb__0()
		{
			_003C_003E4__this.fadeOutingObjects.Add(obj);
			_003C_003E4__this.Remove(obj);
			onStart?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass42_0
	{
		public AdvGraphicLayer _003C_003E4__this;

		public Action onStart;

		public _003C_003Ec__DisplayClass42_0()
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
	private sealed class _003C_003Ec__DisplayClass42_1
	{
		public AdvGraphicObject obj;

		public _003C_003Ec__DisplayClass42_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass42_1()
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

		internal void _003CFadeOutAll_003Eb__0()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.fadeOutingObjects.Add(obj);
			CS_0024_003C_003E8__locals1._003C_003E4__this.currentGraphics.Clear();
			CS_0024_003C_003E8__locals1._003C_003E4__this.DefaultObject = null;
			if (CS_0024_003C_003E8__locals1.onStart != null)
			{
				CS_0024_003C_003E8__locals1.onStart();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public AdvGraphicLayer _003C_003E4__this;

		public AdvGraphicObject obj;

		public Action onStart;

		public _003C_003Ec__DisplayClass47_0()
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

		internal void _003CFadOutParticle_003Eb__0()
		{
			_003C_003E4__this.fadeOutingObjects.Add(obj);
			_003C_003E4__this.Remove(obj);
			onStart?.Invoke();
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		public AdvGraphicLayer _003C_003E4__this;

		public Action onStart;

		public _003C_003Ec__DisplayClass62_0()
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
	private sealed class _003C_003Ec__DisplayClass62_1
	{
		public AdvGraphicObject obj;

		public _003C_003Ec__DisplayClass62_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass62_1()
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

		internal void _003CFadeOutAllObjects_003Eb__0()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.fadeOutingObjects.Add(obj);
			CS_0024_003C_003E8__locals1._003C_003E4__this.Remove(obj);
			if (CS_0024_003C_003E8__locals1.onStart != null)
			{
				CS_0024_003C_003E8__locals1.onStart();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass64_0
	{
		public AdvGraphicLayer _003C_003E4__this;

		public Action onStart;

		public Action onComplete;

		public _003C_003Ec__DisplayClass64_0()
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
	private sealed class _003C_003Ec__DisplayClass64_1
	{
		public AdvGraphicObject obj;

		public _003C_003Ec__DisplayClass64_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass64_1()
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

		internal void _003CSetShaderFloatAllObjects_003Eb__0()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Add(obj);
			CS_0024_003C_003E8__locals1.onStart?.Invoke();
		}

		internal void _003CSetShaderFloatAllObjects_003Eb__1()
		{
			CS_0024_003C_003E8__locals1.onComplete?.Invoke();
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Contains(obj))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Remove(obj);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass65_0
	{
		public AdvGraphicLayer _003C_003E4__this;

		public Action onStart;

		public Action onComplete;

		public _003C_003Ec__DisplayClass65_0()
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
	private sealed class _003C_003Ec__DisplayClass65_1
	{
		public AdvGraphicObject obj;

		public _003C_003Ec__DisplayClass65_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass65_1()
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

		internal void _003CSetShaderColorAllObjects_003Eb__0()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Add(obj);
			CS_0024_003C_003E8__locals1.onStart?.Invoke();
		}

		internal void _003CSetShaderColorAllObjects_003Eb__1()
		{
			CS_0024_003C_003E8__locals1.onComplete?.Invoke();
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Contains(obj))
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Remove(obj);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public AdvGraphicObjectType objectType;

		public _003C_003Ec__DisplayClass67_0()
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

		internal bool _003CIsFadingObjects_003Eb__1(AdvGraphicObject x)
		{
			return x.CheckType(objectType);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass72_0
	{
		public AdvGraphicInfo graphic;

		public AdvGraphicLayer _003C_003E4__this;

		public _003C_003Ec__DisplayClass72_0()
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

		internal void _003CRead_003Eb__0(BinaryReader x)
		{
			graphic = AdvGraphicInfo.ReadGraphicInfo(_003C_003E4__this.Engine, x);
		}
	}

	private Dictionary<string, AdvGraphicObject> currentGraphics = new Dictionary<string, AdvGraphicObject>();

	private List<AdvGraphicObject> fadeOutingObjects = new List<AdvGraphicObject>();

	private List<AdvGraphicObject> settingShaderObjets = new List<AdvGraphicObject>();

	private const int Version = 0;

	public AdvLayerSettingData SettingData { get; protected set; }

	internal abstract AdvLayerSettingData.LayerType LayerType { get; }

	public AdvEngine Engine => Manager.Engine;

	public AdvGraphicManager Manager { get; protected set; }

	protected Transform RootObjects { get; set; }

	public AdvGraphicObject DefaultObject { get; protected set; }

	public Dictionary<string, AdvGraphicObject> CurrentGraphics => currentGraphics;

	public Canvas Canvas { get; protected set; }

	internal bool IsLoading
	{
		get
		{
			foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in currentGraphics)
			{
				if (currentGraphic.Value == null)
				{
					UnityEngine.Debug.LogError("");
				}
				if (currentGraphic.Value.Loader.IsLoading)
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool IsFading
	{
		get
		{
			foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in currentGraphics)
			{
				if (currentGraphic.Value.IsFading)
				{
					return true;
				}
			}
			fadeOutingObjects.RemoveAll((AdvGraphicObject x) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			});
			return fadeOutingObjects.Count > 0;
		}
	}

	internal abstract void Init(AdvGraphicManager manager);

	internal abstract void ResetCanvasRectTransform();

	internal void Add(AdvGraphicObject obj)
	{
		CurrentGraphics.Add(obj.name, obj);
	}

	internal void Remove(AdvGraphicObject obj)
	{
		if (CurrentGraphics.ContainsValue(obj))
		{
			CurrentGraphics.Remove(obj.name);
		}
		if (DefaultObject == obj)
		{
			DefaultObject = null;
		}
	}

	internal AdvGraphicObject Draw(string name, AdvGraphicOperationArg arg)
	{
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals55 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals55.arg = arg;
		CS_0024_003C_003E8__locals55._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals55.arg.ParentGraphic != null)
		{
			_003C_003Ec__DisplayClass33_1 CS_0024_003C_003E8__locals39 = new _003C_003Ec__DisplayClass33_1();
			CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals55;
			CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.obj = GetObjectCreateIfMissing(name + "Parent", CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.ParentGraphic);
			CS_0024_003C_003E8__locals39.childObj = GetObjectCreateIfMissing(name, CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.Graphic);
			if (CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.obj.TargetObject is AdvGraphicObjectCustom2DComm advGraphicObjectCustom2DComm)
			{
				advGraphicObjectCustom2DComm.SetChild(CS_0024_003C_003E8__locals39.childObj);
			}
			CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.obj.Loader.LoadGraphic(CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.ParentGraphic, () =>
			{
				CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.obj.Draw(CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg, CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.GetSkippedFadeTime(CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.Engine), CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.Delay, CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.OnComplete, CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.EaseType);
				if (!CS_0024_003C_003E8__locals39.childObj.Loader.IsLoading && CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.obj.TargetObject is AdvGraphicObjectCustom2DComm advGraphicObjectCustom2DComm2)
				{
					advGraphicObjectCustom2DComm2.SetParent();
				}
			});
			CS_0024_003C_003E8__locals39.childObj.Loader.LoadGraphic(CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.Graphic, () =>
			{
				CS_0024_003C_003E8__locals39.childObj.Draw(CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg, CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.GetSkippedFadeTime(CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1._003C_003E4__this.Engine), CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.Delay, CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.OnComplete, CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.arg.EaseType, drawParent: false);
				if (!CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.obj.Loader.IsLoading && CS_0024_003C_003E8__locals39.CS_0024_003C_003E8__locals1.obj.TargetObject is AdvGraphicObjectCustom2DComm advGraphicObjectCustom2DComm2)
				{
					advGraphicObjectCustom2DComm2.SetParent();
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals55.obj = GetObjectCreateIfMissing(name, CS_0024_003C_003E8__locals55.arg.Graphic);
			CS_0024_003C_003E8__locals55.obj.Loader.LoadGraphic(CS_0024_003C_003E8__locals55.arg.Graphic, () =>
			{
				if (CS_0024_003C_003E8__locals55._003C_003E4__this.SettingData.Name == "BgFrontForDoubleBg")
				{
					CS_0024_003C_003E8__locals55.obj.Draw(CS_0024_003C_003E8__locals55.arg, CS_0024_003C_003E8__locals55.arg.GetSkippedFadeTime(CS_0024_003C_003E8__locals55._003C_003E4__this.Engine), CS_0024_003C_003E8__locals55.arg.Delay, CS_0024_003C_003E8__locals55.arg.OnComplete, CS_0024_003C_003E8__locals55.arg.EaseType, drawParent: false);
					CS_0024_003C_003E8__locals55.obj.CreateBlack();
				}
				else
				{
					CS_0024_003C_003E8__locals55.obj.Draw(CS_0024_003C_003E8__locals55.arg, CS_0024_003C_003E8__locals55.arg.GetSkippedFadeTime(CS_0024_003C_003E8__locals55._003C_003E4__this.Engine), CS_0024_003C_003E8__locals55.arg.Delay, CS_0024_003C_003E8__locals55.arg.OnComplete, CS_0024_003C_003E8__locals55.arg.EaseType);
				}
			});
		}
		return CS_0024_003C_003E8__locals55.obj;
	}

	internal AdvGraphicObject DrawToDefault(string name, AdvGraphicOperationArg arg)
	{
		bool flag = false;
		bool flag2 = false;
		Vector3 localPosition = Vector3.zero;
		if (DefaultObject != null && DefaultObject.LastResource != null)
		{
			if (DefaultObject.name != name)
			{
				flag = true;
			}
			else if (CheckFailedCrossFade(arg))
			{
				flag = true;
				flag2 = true;
				localPosition = DefaultObject.transform.localPosition;
			}
			else
			{
				flag = false;
			}
		}
		AdvGraphicObject advGraphicObject = null;
		if (flag)
		{
			advGraphicObject = DefaultObject;
			Remove(DefaultObject);
		}
		DefaultObject = Draw(name, arg);
		if (flag)
		{
			DefaultObject.AddSwapFadeObject(advGraphicObject);
			float skippedFadeTime = arg.GetSkippedFadeTime(Engine);
			if (LayerType == AdvLayerSettingData.LayerType.Bg)
			{
				StartCoroutine(CoDelayOut(advGraphicObject, skippedFadeTime));
			}
			else
			{
				advGraphicObject.FadeOut(skippedFadeTime, arg.Delay, null, EaseType.Linear);
			}
		}
		if (flag2 && !Manager.IgnoreKeepPositionOnCrossFade)
		{
			DefaultObject.transform.localPosition = localPosition;
		}
		return DefaultObject;
	}

	[IteratorStateMachine(typeof(_003CCoDelayOut_003Ed__35))]
	private IEnumerator CoDelayOut(AdvGraphicObject obj, float delay)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoDelayOut_003Ed__35(0)
		{
			_003C_003E4__this = this,
			obj = obj,
			delay = delay
		};
	}

	protected virtual bool CheckFailedCrossFade(AdvGraphicOperationArg arg)
	{
		if (arg.Graphic.CheckFailedCrossFade(DefaultObject.LastResource))
		{
			return true;
		}
		return DefaultObject.TargetObject.CheckFailedCrossFade(arg.Graphic);
	}

	internal AdvGraphicObject GetObjectCreateIfMissing(string name, AdvGraphicInfo grapic)
	{
		if (grapic == null)
		{
			UnityEngine.Debug.LogError(name + " grapic is null");
			return null;
		}
		if (!currentGraphics.TryGetValue(name, out var value))
		{
			return CreateObject(name, grapic);
		}
		return value;
	}

	protected virtual AdvGraphicObject CreateObject(string name, AdvGraphicInfo grapic, bool resetOnFirst = true)
	{
		AdvGraphicObject advGraphicObject;
		if (grapic.TryGetAdvGraphicObjectPrefab(out var prefab))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
			gameObject.name = name;
			advGraphicObject = gameObject.GetComponent<AdvGraphicObject>();
			LHNGKALMHLN.LNILLCFJMOJ(RootObjects, advGraphicObject.gameObject);
		}
		else
		{
			advGraphicObject = LHNGKALMHLN.DOGLFBDIPAA<AdvGraphicObject>(RootObjects, name);
		}
		advGraphicObject.Init(this, grapic);
		if (resetOnFirst && currentGraphics.Count == 0)
		{
			ResetCanvasRectTransform();
		}
		Add(advGraphicObject);
		return advGraphicObject;
	}

	public void ChangeLayer(bool isDefaultObject, AdvGraphicObject targetObject, AdvChangeLayerRepositionType repositionType, Vector2 targetPosition, float fadeOutTime, float delay, Action onStart = null, Action onComplete = null, EaseType easeType = EaseType.Linear)
	{
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass39_0();
		CS_0024_003C_003E8__locals3.onStart = onStart;
		if (isDefaultObject)
		{
			if (DefaultObject != null)
			{
				FadeOut(DefaultObject.name, fadeOutTime, delay, CS_0024_003C_003E8__locals3.onStart, onComplete, easeType);
			}
			DefaultObject = targetObject;
		}
		Transform transform = targetObject.transform;
		switch (repositionType)
		{
		case AdvChangeLayerRepositionType.KeepLocal:
			targetObject.transform.SetParent(base.transform, worldPositionStays: false);
			onComplete?.Invoke();
			break;
		case AdvChangeLayerRepositionType.ResetLocal:
			targetObject.transform.SetParent(base.transform);
			transform.localEulerAngles = Vector3.zero;
			transform.localScale = Vector3.one;
			targetObject.MoveToTarget(targetPosition, fadeOutTime, delay, () =>
			{
				CS_0024_003C_003E8__locals3.onStart?.Invoke();
			}, onComplete);
			break;
		default:
			targetObject.transform.SetParent(base.transform);
			onComplete?.Invoke();
			break;
		}
		targetObject.gameObject.layer = gameObject.layer;
		targetObject.Layer = this;
		Add(targetObject);
	}

	internal void FadeOut(string name, float fadeTime, float delay, Action onStart, Action onComplete, EaseType easeType)
	{
		_003C_003Ec__DisplayClass40_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass40_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.onStart = onStart;
		if (currentGraphics.TryGetValue(name, out CS_0024_003C_003E8__locals9.obj))
		{
			CS_0024_003C_003E8__locals9.obj.FadeOut(fadeTime, delay, () =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.fadeOutingObjects.Add(CS_0024_003C_003E8__locals9.obj);
				CS_0024_003C_003E8__locals9._003C_003E4__this.Remove(CS_0024_003C_003E8__locals9.obj);
				CS_0024_003C_003E8__locals9.onStart?.Invoke();
			}, onComplete, easeType);
		}
	}

	internal void SkipAllFade()
	{
		foreach (AdvGraphicObject item in new List<AdvGraphicObject>(currentGraphics.Values))
		{
			if (item.FadeTimer != null && item.FadeTimer.IsPlaying)
			{
				item.FadeTimer.SkipToEnd();
			}
			if (item.FadeOutTimer != null && item.FadeOutTimer.IsPlaying)
			{
				item.FadeOutTimer.SkipToEnd();
			}
		}
		foreach (AdvGraphicObject item2 in new List<AdvGraphicObject>(fadeOutingObjects))
		{
			if (item2.FadeTimer != null && item2.FadeTimer.IsPlaying)
			{
				item2.FadeTimer.SkipToEnd();
			}
			if (item2.FadeOutTimer != null && item2.FadeOutTimer.IsPlaying)
			{
				item2.FadeOutTimer.SkipToEnd();
			}
		}
		fadeOutingObjects.Clear();
	}

	internal void FadeOutAll(float fadeTime, float delay, Action onStart, Action onComplete, EaseType easeType)
	{
		_003C_003Ec__DisplayClass42_0 obj = new _003C_003Ec__DisplayClass42_0();
		obj._003C_003E4__this = this;
		obj.onStart = onStart;
		List<AdvGraphicObject> list = new List<AdvGraphicObject>(currentGraphics.Values);
		using (List<AdvGraphicObject>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				_003C_003Ec__DisplayClass42_1 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass42_1();
				CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1 = obj;
				CS_0024_003C_003E8__locals9.obj = enumerator.Current;
				CS_0024_003C_003E8__locals9.obj.FadeOut(fadeTime, delay, () =>
				{
					CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.fadeOutingObjects.Add(CS_0024_003C_003E8__locals9.obj);
					CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.currentGraphics.Clear();
					CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1._003C_003E4__this.DefaultObject = null;
					if (CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.onStart != null)
					{
						CS_0024_003C_003E8__locals9.CS_0024_003C_003E8__locals1.onStart();
					}
				}, onComplete, easeType);
			}
		}
		if (list.Count == 0)
		{
			onComplete?.Invoke();
		}
	}

	internal void FadeOutParticle(string targetName, AdvParticleStopType stopType, float fadeTime, float delay, Action onStart, Action onComplete)
	{
		if (currentGraphics.TryGetValue(targetName, out var value))
		{
			FadOutParticle(value, stopType, fadeTime, delay, onStart, onComplete);
		}
	}

	internal void SkipFadeOutParticle(string targetName)
	{
		if (currentGraphics.TryGetValue(targetName, out var value))
		{
			SkipFadeOutParticle(value);
		}
	}

	internal void FadeOutAllParticle(AdvParticleStopType stopType, float fadeTime, float delay, Action onStart, Action onComplete)
	{
		List<AdvGraphicObject> list = new List<AdvGraphicObject>(currentGraphics.Values);
		foreach (AdvGraphicObject item in list)
		{
			FadOutParticle(item, stopType, fadeTime, delay, onStart, onComplete);
		}
		if (list.Count == 0)
		{
			onComplete?.Invoke();
		}
	}

	internal void SkipFadeOutAllParticle()
	{
		foreach (AdvGraphicObject item in new List<AdvGraphicObject>(currentGraphics.Values))
		{
			SkipFadeOutParticle(item);
		}
	}

	private void FadOutParticle(AdvGraphicObject obj, AdvParticleStopType stopType, float fadeTime, float delay, Action onStart, Action onComplete)
	{
		_003C_003Ec__DisplayClass47_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass47_0();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.obj = obj;
		CS_0024_003C_003E8__locals9.onStart = onStart;
		AdvGraphicObjectParticle advGraphicObjectParticle = CS_0024_003C_003E8__locals9.obj.TargetObject as AdvGraphicObjectParticle;
		if (advGraphicObjectParticle != null)
		{
			advGraphicObjectParticle.Stop(stopType, fadeTime, delay, () =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.fadeOutingObjects.Add(CS_0024_003C_003E8__locals9.obj);
				CS_0024_003C_003E8__locals9._003C_003E4__this.Remove(CS_0024_003C_003E8__locals9.obj);
				CS_0024_003C_003E8__locals9.onStart?.Invoke();
			}, onComplete);
		}
	}

	private void SkipFadeOutParticle(AdvGraphicObject obj)
	{
		AdvGraphicObjectParticle advGraphicObjectParticle = obj.TargetObject as AdvGraphicObjectParticle;
		if (advGraphicObjectParticle != null)
		{
			advGraphicObjectParticle.SkipStop();
		}
	}

	public AdvGraphicObject FindParticle(string targetName)
	{
		AdvGraphicObject advGraphicObject = Find(targetName);
		if (advGraphicObject != null && advGraphicObject.TargetObject is AdvGraphicObjectParticle)
		{
			return advGraphicObject;
		}
		return null;
	}

	internal void Clear()
	{
		foreach (AdvGraphicObject item in new List<AdvGraphicObject>(currentGraphics.Values))
		{
			item.Clear();
		}
		currentGraphics.Clear();
		foreach (AdvGraphicObject fadeOutingObject in fadeOutingObjects)
		{
			if (fadeOutingObject != null)
			{
				fadeOutingObject.Clear();
			}
		}
		DefaultObject = null;
	}

	internal bool IsEqualDefaultGraphicName(string name)
	{
		if (DefaultObject != null)
		{
			return DefaultObject.name == name;
		}
		return false;
	}

	internal bool Contains(string name)
	{
		return currentGraphics.ContainsKey(name);
	}

	internal AdvGraphicObject Find(string name)
	{
		if (currentGraphics.TryGetValue(name, out var value))
		{
			return value;
		}
		return null;
	}

	internal AdvGraphicObject FindFadeOutingObject(string name)
	{
		foreach (AdvGraphicObject fadeOutingObject in fadeOutingObjects)
		{
			if (fadeOutingObject != null && fadeOutingObject.name == name)
			{
				return fadeOutingObject;
			}
		}
		return null;
	}

	internal void AddAllGraphics(List<AdvGraphicObject> graphics)
	{
		graphics.AddRange(currentGraphics.Values);
	}

	internal void SkipFade()
	{
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in currentGraphics)
		{
			currentGraphic.Value.SkipFade();
		}
		foreach (AdvGraphicObject fadeOutingObject in fadeOutingObjects)
		{
			if (fadeOutingObject != null)
			{
				fadeOutingObject.Clear();
			}
		}
		fadeOutingObjects.Clear();
	}

	internal void SkipSetShader()
	{
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in currentGraphics)
		{
			currentGraphic.Value.SkipSetShader();
		}
		foreach (AdvGraphicObject settingShaderObjet in settingShaderObjets)
		{
			if (settingShaderObjet != null)
			{
				settingShaderObjet.SkipSetShader();
			}
		}
		settingShaderObjets.Clear();
	}

	public void FadeOutAllObjects(AdvGraphicObjectType objectType, float fadeTime, float delay, Action onStart, Action onComplete, EaseType easeType)
	{
		_003C_003Ec__DisplayClass62_0 obj = new _003C_003Ec__DisplayClass62_0();
		obj._003C_003E4__this = this;
		obj.onStart = onStart;
		List<AdvGraphicObject> list = new List<AdvGraphicObject>(currentGraphics.Values);
		using (List<AdvGraphicObject>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				_003C_003Ec__DisplayClass62_1 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass62_1();
				CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1 = obj;
				CS_0024_003C_003E8__locals10.obj = enumerator.Current;
				if (!CS_0024_003C_003E8__locals10.obj.CheckType(objectType))
				{
					continue;
				}
				CS_0024_003C_003E8__locals10.obj.FadeOut(fadeTime, delay, () =>
				{
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.fadeOutingObjects.Add(CS_0024_003C_003E8__locals10.obj);
					CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1._003C_003E4__this.Remove(CS_0024_003C_003E8__locals10.obj);
					if (CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.onStart != null)
					{
						CS_0024_003C_003E8__locals10.CS_0024_003C_003E8__locals1.onStart();
					}
				}, onComplete, easeType);
			}
		}
		if (list.Count == 0)
		{
			onComplete?.Invoke();
		}
	}

	public void SkipFadeOutAllObjects(AdvGraphicObjectType objectType)
	{
		foreach (AdvGraphicObject fadeOutingObject in fadeOutingObjects)
		{
			if (fadeOutingObject.CheckType(objectType))
			{
				if (fadeOutingObject.FadeTimer != null && fadeOutingObject.FadeTimer.IsPlaying)
				{
					fadeOutingObject.FadeTimer.SkipToEnd();
				}
				else
				{
					fadeOutingObject.Clear();
				}
			}
		}
		fadeOutingObjects.Clear();
	}

	public void SetShaderFloatAllObjects(AdvGraphicObjectType objectType, string target, float from, float to, float fadeTime, float delay, Action onStart, Action onComplete)
	{
		_003C_003Ec__DisplayClass64_0 obj = new _003C_003Ec__DisplayClass64_0();
		obj._003C_003E4__this = this;
		obj.onStart = onStart;
		obj.onComplete = onComplete;
		List<AdvGraphicObject> list = new List<AdvGraphicObject>(currentGraphics.Values);
		using (List<AdvGraphicObject>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				_003C_003Ec__DisplayClass64_1 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass64_1();
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = obj;
				CS_0024_003C_003E8__locals12.obj = enumerator.Current;
				if (!CS_0024_003C_003E8__locals12.obj.CheckType(objectType))
				{
					continue;
				}
				CS_0024_003C_003E8__locals12.obj.SetShaderFloat(target, from, to, fadeTime, delay, () =>
				{
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Add(CS_0024_003C_003E8__locals12.obj);
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.onStart?.Invoke();
				}, () =>
				{
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.onComplete?.Invoke();
					if (CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Contains(CS_0024_003C_003E8__locals12.obj))
					{
						CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Remove(CS_0024_003C_003E8__locals12.obj);
					}
				});
			}
		}
		if (list.Count == 0 && obj.onComplete != null)
		{
			obj.onComplete();
		}
	}

	public void SetShaderColorAllObjects(AdvGraphicObjectType objectType, string target, Color from, Color to, float fadeTime, float delay, Action onStart, Action onComplete)
	{
		_003C_003Ec__DisplayClass65_0 obj = new _003C_003Ec__DisplayClass65_0();
		obj._003C_003E4__this = this;
		obj.onStart = onStart;
		obj.onComplete = onComplete;
		List<AdvGraphicObject> list = new List<AdvGraphicObject>(currentGraphics.Values);
		using (List<AdvGraphicObject>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				_003C_003Ec__DisplayClass65_1 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass65_1();
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = obj;
				CS_0024_003C_003E8__locals12.obj = enumerator.Current;
				if (!CS_0024_003C_003E8__locals12.obj.CheckType(objectType))
				{
					continue;
				}
				CS_0024_003C_003E8__locals12.obj.SetShaderColor(target, from, to, fadeTime, delay, () =>
				{
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Add(CS_0024_003C_003E8__locals12.obj);
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.onStart?.Invoke();
				}, () =>
				{
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.onComplete?.Invoke();
					if (CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Contains(CS_0024_003C_003E8__locals12.obj))
					{
						CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.settingShaderObjets.Remove(CS_0024_003C_003E8__locals12.obj);
					}
				});
			}
		}
		if (list.Count == 0 && obj.onComplete != null)
		{
			obj.onComplete();
		}
	}

	public void SkipSetShaderAllObjects(AdvGraphicObjectType objectType)
	{
		foreach (AdvGraphicObject settingShaderObjet in settingShaderObjets)
		{
			if (settingShaderObjet.CheckType(objectType) && settingShaderObjet.ShaderTimer != null && settingShaderObjet.ShaderTimer.IsPlaying)
			{
				settingShaderObjet.ShaderTimer.SkipToEnd();
			}
		}
		settingShaderObjets.Clear();
	}

	public bool IsFadingObjects(AdvGraphicObjectType objectType)
	{
		_003C_003Ec__DisplayClass67_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass67_0();
		CS_0024_003C_003E8__locals3.objectType = objectType;
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in currentGraphics)
		{
			AdvGraphicObject value = currentGraphic.Value;
			if (value.CheckType(CS_0024_003C_003E8__locals3.objectType) && value.IsFading)
			{
				return true;
			}
		}
		fadeOutingObjects.RemoveAll((AdvGraphicObject x) =>
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < 99)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		});
		return fadeOutingObjects.Exists((AdvGraphicObject x) => x.CheckType(CS_0024_003C_003E8__locals3.objectType));
	}

	public void SkipFadeObjects(AdvGraphicObjectType objectType)
	{
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in currentGraphics)
		{
			if (currentGraphic.Value.CheckType(objectType))
			{
				currentGraphic.Value.SkipFade();
			}
		}
		foreach (AdvGraphicObject fadeOutingObject in fadeOutingObjects)
		{
			if (fadeOutingObject != null && fadeOutingObject.CheckType(objectType))
			{
				fadeOutingObject.Clear();
			}
		}
	}

	public void SkipSetShaderObjects(AdvGraphicObjectType objectType)
	{
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in currentGraphics)
		{
			if (currentGraphic.Value.CheckType(objectType))
			{
				currentGraphic.Value.SkipSetShader();
			}
		}
	}

	public virtual void Write(BinaryWriter writer)
	{
		writer.Write(0);
		writer.AOGJODHANIM(transform);
		int num = 0;
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic in CurrentGraphics)
		{
			if (currentGraphic.Value.EnableSaveObject())
			{
				num++;
			}
		}
		writer.Write(num);
		foreach (KeyValuePair<string, AdvGraphicObject> currentGraphic2 in CurrentGraphics)
		{
			if (currentGraphic2.Value.EnableSaveObject())
			{
				writer.Write(currentGraphic2.Key);
				writer.DDMIGMGFADP(currentGraphic2.Value.LastResource.OnWrite);
				writer.DDMIGMGFADP(currentGraphic2.Value.Write);
			}
		}
		writer.Write((DefaultObject == null) ? "" : DefaultObject.name);
	}

	public virtual void Read(BinaryReader reader)
	{
		int num = reader.ReadInt32();
		if (num < 0 || num > 0)
		{
			UnityEngine.Debug.LogError(LanguageErrorMsg.LocalizeTextFormat(ErrorMsg.UnknownVersion, num));
			return;
		}
		reader.LIGABNLFMNB(transform);
		int num2 = reader.ReadInt32();
		for (int i = 0; i < num2; i++)
		{
			_003C_003Ec__DisplayClass72_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass72_0();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			string text = reader.ReadString();
			CS_0024_003C_003E8__locals6.graphic = null;
			reader.LLINGPAECFD((BinaryReader x) =>
			{
				CS_0024_003C_003E8__locals6.graphic = AdvGraphicInfo.ReadGraphicInfo(CS_0024_003C_003E8__locals6._003C_003E4__this.Engine, x);
			});
			byte[] buffer = reader.LLINGPAECFD();
			CreateObject(text, CS_0024_003C_003E8__locals6.graphic, resetOnFirst: false).Read(buffer, CS_0024_003C_003E8__locals6.graphic);
		}
		string text2 = reader.ReadString();
		DefaultObject = Find(text2);
	}
}
