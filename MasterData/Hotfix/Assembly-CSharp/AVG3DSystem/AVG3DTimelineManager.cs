using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Timeline;

namespace AVG3DSystem;

public class AVG3DTimelineManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class KNCNKMKFHKD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public List<MLAFDGOEEII> tlCommandList;

		public AVG3DTimelineManager _003C_003E4__this;

		public AVG3DThread currentTread;

		private MLAFDGOEEII _003CtlCommand_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid branch target*/;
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
				/*Error near IL_0002: Invalid branch target*/;
			}
		}

		[DebuggerHidden]
		public KNCNKMKFHKD(int _003C_003E1__state)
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
			AVG3DTimelineManager aVG3DTimelineManager = _003C_003E4__this;
			int num2;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (tlCommandList.Count == 0)
				{
					return false;
				}
				aVG3DTimelineManager.IKPLFMIINBP();
				if (tlCommandList.Count > 0)
				{
					aVG3DTimelineManager.NFDFJIEKDMG = currentTread;
					aVG3DTimelineManager.KHDEDMCFKIL = 0;
					aVG3DTimelineManager.AMKECDIKOCK = tlCommandList;
				}
				_003CtlCommand_003E5__2 = null;
				goto IL_023a;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00a7;
			case 2:
				_003C_003E1__state = -1;
				goto IL_0138;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_023a;
				}
				IL_0138:
				if (!_003CtlCommand_003E5__2.PIPFPHLHFGG())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				_003CtlCommand_003E5__2.PLICMPDKOLA = currentTread;
				_003CtlCommand_003E5__2.MLPLHOKHBLE(aVG3DTimelineManager.AFCNKFAELJK);
				aVG3DTimelineManager.engine.MLJFNPFHCPC(AVG3DEngine.HHLNPOJHFGN.Timeline);
				goto IL_0173;
				IL_0173:
				num2 = aVG3DTimelineManager.KHDEDMCFKIL + 1;
				if (num2 < tlCommandList.Count)
				{
					if (aVG3DTimelineManager.DDLJMLHIELB != null)
					{
						aVG3DTimelineManager.DDLJMLHIELB.OIABGGFHNCL();
					}
					aVG3DTimelineManager.DDLJMLHIELB = tlCommandList.get_Item(num2);
					aVG3DTimelineManager.DDLJMLHIELB.HCNACLAIJAB(aVG3DTimelineManager.AFCNKFAELJK);
				}
				goto IL_01c0;
				IL_00a7:
				if (!aVG3DTimelineManager.DDLJMLHIELB.PIPFPHLHFGG())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003CtlCommand_003E5__2 = aVG3DTimelineManager.DDLJMLHIELB;
				aVG3DTimelineManager.DDLJMLHIELB = null;
				_003CtlCommand_003E5__2.PLICMPDKOLA = currentTread;
				_003CtlCommand_003E5__2.MLPLHOKHBLE(aVG3DTimelineManager.AFCNKFAELJK);
				aVG3DTimelineManager.engine.MLJFNPFHCPC(AVG3DEngine.HHLNPOJHFGN.Timeline);
				goto IL_0173;
				IL_023a:
				if (aVG3DTimelineManager.KHDEDMCFKIL < tlCommandList.Count)
				{
					if (_003CtlCommand_003E5__2 == null)
					{
						if (aVG3DTimelineManager.DDLJMLHIELB != null)
						{
							goto IL_00a7;
						}
						_003CtlCommand_003E5__2 = tlCommandList.get_Item(aVG3DTimelineManager.KHDEDMCFKIL);
						_003CtlCommand_003E5__2.HCNACLAIJAB(aVG3DTimelineManager.AFCNKFAELJK);
						goto IL_0138;
					}
					goto IL_01c0;
				}
				return false;
				IL_01c0:
				if (!_003CtlCommand_003E5__2.KOKDAPHLDLA(aVG3DTimelineManager.AFCNKFAELJK))
				{
					aVG3DTimelineManager.KHDEDMCFKIL++;
					aVG3DTimelineManager.CDLELJEKGEN = _003CtlCommand_003E5__2;
					_003CtlCommand_003E5__2 = null;
					if (aVG3DTimelineManager.KHDEDMCFKIL >= tlCommandList.Count)
					{
						if (aVG3DTimelineManager.DDLJMLHIELB != null)
						{
							aVG3DTimelineManager.DDLJMLHIELB.OIABGGFHNCL();
							aVG3DTimelineManager.DDLJMLHIELB = null;
						}
						return false;
					}
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			}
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
	private sealed class HANIJIDBFAA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DTimelineManager _003C_003E4__this;

		public AVG3DThread currentTread;

		private MLAFDGOEEII _003CtlCommand_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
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
				if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public HANIJIDBFAA(int _003C_003E1__state)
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
			AVG3DTimelineManager aVG3DTimelineManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (aVG3DTimelineManager.DDLJMLHIELB != null)
				{
					aVG3DTimelineManager.DDLJMLHIELB.OIABGGFHNCL();
					aVG3DTimelineManager.DDLJMLHIELB = null;
				}
				if (aVG3DTimelineManager.AMKECDIKOCK.Count == 0)
				{
					return false;
				}
				aVG3DTimelineManager.engine.BDIHCPNKFOO.KJKHOEOBEPE(JLDANEKNAAH: true);
				aVG3DTimelineManager.NFDFJIEKDMG = currentTread;
				aVG3DTimelineManager.KHDEDMCFKIL = aVG3DTimelineManager.AMKECDIKOCK.Count - 1;
				if (aVG3DTimelineManager.KHDEDMCFKIL == 0)
				{
					return false;
				}
				for (int i = 0; i < aVG3DTimelineManager.KHDEDMCFKIL; i++)
				{
					aVG3DTimelineManager.AMKECDIKOCK.get_Item(i).OIABGGFHNCL();
				}
				_003CtlCommand_003E5__2 = null;
				goto IL_019e;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_0103;
			case 2:
				{
					_003C_003E1__state = -1;
					goto IL_019e;
				}
				IL_0103:
				if (!_003CtlCommand_003E5__2.PIPFPHLHFGG())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				_003CtlCommand_003E5__2.PLICMPDKOLA = currentTread;
				_003CtlCommand_003E5__2.MLPLHOKHBLE(aVG3DTimelineManager.AFCNKFAELJK);
				aVG3DTimelineManager.engine.MLJFNPFHCPC(AVG3DEngine.HHLNPOJHFGN.Timeline);
				goto IL_013e;
				IL_019e:
				if (aVG3DTimelineManager.KHDEDMCFKIL < aVG3DTimelineManager.AMKECDIKOCK.Count)
				{
					if (_003CtlCommand_003E5__2 == null)
					{
						_003CtlCommand_003E5__2 = aVG3DTimelineManager.AMKECDIKOCK.get_Item(aVG3DTimelineManager.KHDEDMCFKIL);
						_003CtlCommand_003E5__2.HCNACLAIJAB(aVG3DTimelineManager.AFCNKFAELJK);
						goto IL_0103;
					}
					goto IL_013e;
				}
				return false;
				IL_013e:
				if (!_003CtlCommand_003E5__2.KOKDAPHLDLA(aVG3DTimelineManager.AFCNKFAELJK))
				{
					aVG3DTimelineManager.KHDEDMCFKIL++;
					aVG3DTimelineManager.CDLELJEKGEN = _003CtlCommand_003E5__2;
					_003CtlCommand_003E5__2 = null;
					if (aVG3DTimelineManager.KHDEDMCFKIL >= aVG3DTimelineManager.AMKECDIKOCK.Count)
					{
						return false;
					}
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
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
	private sealed class BHHDLBBDEGA
	{
		public AVG3DTimelineManager _003C_003E4__this;

		public string name;

		public string modelName;

		public Action<GameObject, PlayableDirector> onLoaded;

		internal void JIAFOJLADNN(string path, UnityEngine.Object o, object u)
		{
			GameObject pJIBLJBPEAO = (GameObject)o;
			_003C_003E4__this.NHHDBJAEPHJ(pJIBLJBPEAO, name, modelName, onLoaded);
		}

		public BHHDLBBDEGA()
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

	private static HashSet<string> HGLCINMOEEK = new HashSet<string>();

	private static HashSet<string> DLAIPIPNFMA = new HashSet<string>();

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	protected AVG3DTimelineTransition timelineTransition;

	[SerializeField]
	protected AVG3DTimelineShift timelineShift;

	public bool UseTimelineTransition;

	private float MEPAEPNDMCE = 0.5f;

	private AVG3DThread NFDFJIEKDMG;

	private int KHDEDMCFKIL;

	private List<MLAFDGOEEII> AMKECDIKOCK = new List<MLAFDGOEEII>();

	private MLAFDGOEEII CDLELJEKGEN;

	private MLAFDGOEEII DDLJMLHIELB;

	private List<JJMBFFJGNJO> KBJJNLFNJLE = new List<JJMBFFJGNJO>();

	private bool CNCHJCGJPNG;

	private float GHFOKKPMMAE;

	private float HJMKCLFPFAO = 5f;

	private PlayableGraph GOCKCDLBLJJ;

	private AnimationMixerPlayable GMPJDHKPAMF;

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public AVG3DTimelineTransition ANAKJGIMPON => JGEJNDODHIP.MCJFCCOOKJM(this, ref timelineTransition);

	public AVG3DTimelineShift ACALHNJHAAI => JGEJNDODHIP.MCJFCCOOKJM(this, ref timelineShift);

	public List<JJMBFFJGNJO> BJOAGADFGJA => KBJJNLFNJLE;

	public void PIFIAFLLGNF()
	{
	}

	public void EAGDHAGABCO()
	{
		foreach (JJMBFFJGNJO item in KBJJNLFNJLE)
		{
			item.NIJCKENBIHJ();
		}
		KBJJNLFNJLE.Clear();
	}

	public void CFGKOGAFLFM(GameObject CMGBGHBDKHN)
	{
		GameObject gameObject = engine.IEMJPCPOJKP.JIPOHBMMHEL("CommanderNeutral") ?? engine.IEMJPCPOJKP.JIPOHBMMHEL("Commander");
		foreach (Transform item in CMGBGHBDKHN.transform)
		{
			ADONOKEGLCA[] components = item.GetComponents<ADONOKEGLCA>();
			if (components.Length == 0)
			{
				continue;
			}
			string text = item.name;
			int num = text.LastIndexOf('_');
			if (num < 0 || num >= text.Length - 1)
			{
				continue;
			}
			string text2 = text.Substring(num + 1);
			GameObject gameObject2 = null;
			if (text2.StartsWith("Commander"))
			{
				gameObject2 = gameObject;
			}
			else if (NBEONEMJACO(text2))
			{
				gameObject2 = engine.IEMJPCPOJKP.JIPOHBMMHEL(text2);
			}
			if (!(gameObject2 == null))
			{
				ADONOKEGLCA[] array = components;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].GDIBHDCKNEP(gameObject2);
				}
			}
		}
	}

	public bool EGAEOECFBBK(string KDFPNPBLNAM)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(KDFPNPBLNAM))
		{
			return true;
		}
		if (KBJJNLFNJLE.Count == 0)
		{
			return true;
		}
		JJMBFFJGNJO jJMBFFJGNJO = KBJJNLFNJLE.Last();
		if (KDFPNPBLNAM.Contains(jJMBFFJGNJO.EDGGCNDMEDE.CMGBGHBDKHN.gameObject.name.Replace("(Clone)", "")))
		{
			if (!jJMBFFJGNJO.GAGEACEDDFI)
			{
				return jJMBFFJGNJO.CNBDDGNLOIM >= 0.5;
			}
			return true;
		}
		return true;
	}

	public void KBGHJLHNIGN(GameObject LCMEBCKIGLP, GameObject CMGBGHBDKHN, PlayableDirector ACFBODIHAAH)
	{
		GameObject gameObject = engine.IEMJPCPOJKP.JIPOHBMMHEL("CommanderNeutral") ?? engine.IEMJPCPOJKP.JIPOHBMMHEL("Commander");
		foreach (PlayableBinding output in ACFBODIHAAH.playableAsset.outputs)
		{
			if (output.streamName.Equals("Character"))
			{
				if (!(LCMEBCKIGLP == null))
				{
					ACFBODIHAAH.SetGenericBinding(output.sourceObject, LCMEBCKIGLP.GGIKAPJFCNL<Animator>());
					LCMEBCKIGLP.transform.SetPositionAndRotation(ACFBODIHAAH.transform.position, ACFBODIHAAH.transform.rotation);
					LCMEBCKIGLP.transform.localScale = ACFBODIHAAH.transform.localScale;
				}
			}
			else if (output.streamName.Equals("Commander"))
			{
				if (!(gameObject == null))
				{
					ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject.GGIKAPJFCNL<Animator>());
					gameObject.transform.SetPositionAndRotation(ACFBODIHAAH.transform.position, ACFBODIHAAH.transform.rotation);
					gameObject.transform.localScale = ACFBODIHAAH.transform.localScale;
				}
			}
			else if (NBEONEMJACO(output.streamName))
			{
				string streamName = output.streamName;
				GameObject gameObject2 = engine.IEMJPCPOJKP.JIPOHBMMHEL(streamName);
				if (!(gameObject2 == null))
				{
					engine.IEMJPCPOJKP.HILGKGABAMI(streamName).KJKHOEOBEPE(JLDANEKNAAH: false);
					ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject2.GGIKAPJFCNL<Animator>());
					gameObject2.transform.SetPositionAndRotation(ACFBODIHAAH.transform.position, ACFBODIHAAH.transform.rotation);
					gameObject2.transform.localScale = ACFBODIHAAH.transform.localScale;
				}
			}
			else if (output.streamName.Equals("Camera") || output.streamName.Contains("Camera_"))
			{
				Transform transform = CMGBGHBDKHN.transform.Find("Camera");
				if (transform != null)
				{
					transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
			else if (output.streamName.Equals("OilVfx"))
			{
				if (LCMEBCKIGLP == null)
				{
					continue;
				}
				GameObject[] array = (from t in LCMEBCKIGLP.GetComponentsInChildren<Transform>(includeInactive: true).Where((Transform t) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Unknown opcode: 0xC4*/;
					})
					select t.gameObject).ToArray();
				if (array.Length != 0)
				{
					GameObject obj = array[0];
					obj.KJKHOEOBEPE(JLDANEKNAAH: true);
					Animator component = obj.GetComponent<Animator>();
					if (!(component == null))
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, component);
					}
				}
			}
			else if (output.streamName.Equals("WaterVfxP1"))
			{
				if (LCMEBCKIGLP == null)
				{
					continue;
				}
				GameObject[] array2 = (from t in LCMEBCKIGLP.GetComponentsInChildren<Transform>(includeInactive: true).Where((Transform t) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
						{
							throw new ArithmeticException();
						}
						if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						switch ((int)/*Error near IL_0025: Stack underflow*/)
						{
						default:
							/*Error: End of method reached without returning.*/;
						case 0:
							/*Error: Invalid branch target*/;
						case 1:
							/*Error: Invalid branch target*/;
						case 2:
							/*Error: Invalid branch target*/;
						case 3:
							/*Error: Invalid branch target*/;
						case 4:
							/*Error: Invalid branch target*/;
						}
					})
					select t.gameObject).ToArray();
				if (array2.Length != 0)
				{
					GameObject obj2 = array2[0];
					obj2.KJKHOEOBEPE(JLDANEKNAAH: true);
					Animator component2 = obj2.GetComponent<Animator>();
					if (!(component2 == null))
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, component2);
					}
				}
			}
			else if (output.streamName.Equals("WaterVfx"))
			{
				if (LCMEBCKIGLP == null)
				{
					continue;
				}
				GameObject[] array3 = (from t in LCMEBCKIGLP.GetComponentsInChildren<Transform>(includeInactive: true)
					where t.name.EndsWith("_water_vfx") && !t.name.Contains("_P1_")
					select t.gameObject).ToArray();
				if (array3.Length != 0)
				{
					GameObject obj3 = array3[0];
					obj3.KJKHOEOBEPE(JLDANEKNAAH: true);
					Animator component3 = obj3.GetComponent<Animator>();
					if (!(component3 == null))
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, component3);
					}
				}
			}
			else if (output.streamName.Equals("CommanderModelLgpBehaviour"))
			{
				if (!(gameObject == null))
				{
					ModelLgpBehaviour component4 = gameObject.GetComponent<ModelLgpBehaviour>();
					if (!(component4 == null))
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, component4);
					}
				}
			}
			else if (output.streamName.Equals("CharacterModelLgpBehaviour"))
			{
				if (!(LCMEBCKIGLP == null))
				{
					ModelLgpBehaviour component5 = LCMEBCKIGLP.GetComponent<ModelLgpBehaviour>();
					if (!(component5 == null))
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, component5);
					}
				}
			}
			else if (output.sourceObject is AVG3DDepthOfFieldTrack)
			{
				if (engine.IBLHFEPPAHI.MetaData != null)
				{
					GameObject gameObject3 = engine.IBLHFEPPAHI.MetaData.HNOGMECDACG(output.streamName);
					if (!(gameObject3 == null) && !(gameObject3.GetComponent<Volume>() == null))
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject3.GetComponent<Volume>());
					}
				}
			}
			else if (output.sourceObject is AVG3DMainLightTrack)
			{
				if (engine.IBLHFEPPAHI.MetaData != null)
				{
					GameObject gameObject4 = GameObject.Find("_LightSetting/main_light");
					if (!(gameObject4 == null) && !(gameObject4.GetComponent<Light>() == null))
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject4.GetComponent<Light>());
					}
				}
			}
			else if (output.sourceObject is AVG3DSpotLightTrack aVG3DSpotLightTrack)
			{
				if (engine.IBLHFEPPAHI.MetaData == null)
				{
					continue;
				}
				string text = "";
				foreach (TimelineClip clip in aVG3DSpotLightTrack.GetClips())
				{
					if (!(clip.asset == null) && clip.asset is AVG3DSpotLightAsset { spotLightBehaviour: { } spotLightBehaviour })
					{
						text = spotLightBehaviour.LightNamePC;
					}
				}
				if (text == "")
				{
					LoggerHelper.Error("[AVG3D] BindTimelineTrack SpotLightName is Empty.");
					continue;
				}
				GameObject gameObject5 = GameObject.Find(text);
				if (gameObject5 == null)
				{
					LoggerHelper.Error("[AVG3D] BindTimelineTrack SpotLight == null. " + text);
				}
				else if (gameObject5.GetComponent<Light>() == null)
				{
					LoggerHelper.Error("[AVG3D] BindTimelineTrack light.GetComponent<Light>() == null.");
				}
				else
				{
					ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject5.GetComponent<Light>());
				}
			}
			else if (output.sourceObject is AVG3DRotationConstraintTrack aVG3DRotationConstraintTrack)
			{
				if (engine.IBLHFEPPAHI.MetaData == null)
				{
					continue;
				}
				string text2 = "";
				foreach (TimelineClip clip2 in aVG3DRotationConstraintTrack.GetClips())
				{
					if (!(clip2.asset == null) && clip2.asset is AVG3DRotationConstraintAsset { rotationConstraintBehaviour: { } rotationConstraintBehaviour })
					{
						text2 = rotationConstraintBehaviour.GameobjectName;
					}
				}
				if (text2 == "")
				{
					LoggerHelper.Error("[AVG3D] BindTimelineTrack AVG3DRotationConstraintTrack is Empty.");
					continue;
				}
				GameObject gameObject6 = GameObject.Find(text2);
				if (gameObject6 == null)
				{
					LoggerHelper.Error("[AVG3D] BindTimelineTrack AVG3DRotationConstraintTrack == null. " + text2);
				}
				else if (gameObject6.GetComponent<RotationConstraint>() == null)
				{
					LoggerHelper.Error("[AVG3D] BindTimelineTrack rcComponent.GetComponent<RotationConstraint>() == null.");
				}
				else
				{
					ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject6.GetComponent<RotationConstraint>());
				}
			}
			else
			{
				if (engine.IBLHFEPPAHI.MetaData == null)
				{
					continue;
				}
				GameObject gameObject7 = engine.IBLHFEPPAHI.MetaData.HNOGMECDACG(output.streamName);
				if (!(gameObject7 == null))
				{
					if (output.sourceObject is AnimationTrack)
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject7.GGIKAPJFCNL<Animator>());
					}
					else if (output.sourceObject is ActivationTrack)
					{
						ACFBODIHAAH.SetGenericBinding(output.sourceObject, gameObject7);
					}
					if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.FBHBKJPDNOE.ContainsKey(output.streamName) && engine.IBLHFEPPAHI.MetaData.FBHBKJPDNOE.get_Item(output.streamName).NIEPBAHFJHB)
					{
						gameObject7.transform.SetPositionAndRotation(ACFBODIHAAH.transform.position, ACFBODIHAAH.transform.rotation);
						gameObject7.transform.localScale = ACFBODIHAAH.transform.localScale;
					}
				}
			}
		}
	}

	private void Update()
	{
		foreach (JJMBFFJGNJO item in KBJJNLFNJLE)
		{
			item.Update();
		}
	}

	public void HGLPLFPBHAA(GameObject LCMEBCKIGLP, GameObject CMGBGHBDKHN, PlayableDirector ACFBODIHAAH)
	{
		foreach (Transform item in CMGBGHBDKHN.transform)
		{
			if (!(item.name == "Wet_Character"))
			{
				continue;
			}
			WetEffectSetting component = item.GetComponent<WetEffectSetting>();
			if (!(LCMEBCKIGLP == null) && !(component == null))
			{
				component.AMBIGLCEAHC(LCMEBCKIGLP);
				ReplaceableModel component2 = LCMEBCKIGLP.GetComponent<ReplaceableModel>();
				if (component2 != null)
				{
					component2.AGAKJPBGHGE = component;
				}
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		engine.BDIHCPNKFOO.KJKHOEOBEPE(JLDANEKNAAH: true);
		NFDFJIEKDMG = null;
		KHDEDMCFKIL = 0;
		foreach (MLAFDGOEEII item in AMKECDIKOCK)
		{
			item.OIABGGFHNCL();
		}
		AMKECDIKOCK.Clear();
		if (CDLELJEKGEN != null)
		{
			CDLELJEKGEN.OIABGGFHNCL();
		}
		CDLELJEKGEN = null;
		if (DDLJMLHIELB != null)
		{
			DDLJMLHIELB.OIABGGFHNCL();
			DDLJMLHIELB = null;
		}
		EAGDHAGABCO();
		CNCHJCGJPNG = false;
		GHFOKKPMMAE = 0f;
		if (GOCKCDLBLJJ.IsValid())
		{
			GOCKCDLBLJJ.Destroy();
		}
		CGBMGEDJEOK.GIHGGCIHBLK(30145);
		DEKPIDPFFNG();
	}

	private void IKPLFMIINBP()
	{
		engine.BDIHCPNKFOO.KJKHOEOBEPE(JLDANEKNAAH: true);
		NFDFJIEKDMG = null;
		KHDEDMCFKIL = 0;
		foreach (MLAFDGOEEII item in AMKECDIKOCK)
		{
			item.OIABGGFHNCL();
		}
		AMKECDIKOCK.Clear();
		if (DDLJMLHIELB != null)
		{
			DDLJMLHIELB.OIABGGFHNCL();
			DDLJMLHIELB = null;
		}
	}

	public bool DHIDOAEJPMI()
	{
		if (KBJJNLFNJLE.Count == 0)
		{
			return false;
		}
		JJMBFFJGNJO jJMBFFJGNJO = KBJJNLFNJLE.Last();
		if (jJMBFFJGNJO.GCKEKIHDCJN && jJMBFFJGNJO.EDGGCNDMEDE != null)
		{
			return jJMBFFJGNJO.EDGGCNDMEDE.EIJJJNEBLLN;
		}
		return false;
	}

	public void FNJADAHHACA()
	{
		if (engine.IBLHFEPPAHI.MetaData == null)
		{
			return;
		}
		foreach (JJMBFFJGNJO item in KBJJNLFNJLE)
		{
			GameObject cMGBGHBDKHN = item.CMGBGHBDKHN;
			Transform[] componentsInChildren = cMGBGHBDKHN.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform in componentsInChildren)
			{
				if (!(transform == cMGBGHBDKHN.transform))
				{
					if (engine.IBLHFEPPAHI.MetaData.FBHDJINEDCI(transform.name))
					{
						transform.KJKHOEOBEPE(JLDANEKNAAH: true);
					}
					if (engine.IBLHFEPPAHI.MetaData.ICMIMAMICNA(transform.name))
					{
						transform.KJKHOEOBEPE(JLDANEKNAAH: false);
					}
				}
			}
		}
	}

	[IteratorStateMachine(typeof(HANIJIDBFAA))]
	public IEnumerator OIKCPCODBCC(AVG3DThread NFDFJIEKDMG)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HANIJIDBFAA(0)
		{
			_003C_003E4__this = this,
			currentTread = NFDFJIEKDMG
		};
	}

	public bool AFPHECIBJDD(string KDFPNPBLNAM)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(KDFPNPBLNAM))
		{
			return false;
		}
		if (KBJJNLFNJLE.Count == 0)
		{
			return false;
		}
		JJMBFFJGNJO jJMBFFJGNJO = KBJJNLFNJLE.Last();
		if (KDFPNPBLNAM.Contains(jJMBFFJGNJO.EDGGCNDMEDE.CMGBGHBDKHN.gameObject.name.Replace("(Clone)", "")))
		{
			return true;
		}
		return false;
	}

	internal void HEAHGBMBIPL()
	{
		foreach (JJMBFFJGNJO item in KBJJNLFNJLE)
		{
			item.LDMECGJELCA();
		}
	}

	public JJMBFFJGNJO AOLFMNDPBKE(JJMBFFJGNJO.EPCHOPLBEOB BLBAOLKJKLI)
	{
		ANAKJGIMPON.BDFHPABDAFO();
		JJMBFFJGNJO jJMBFFJGNJO = new JJMBFFJGNJO(engine);
		if (KBJJNLFNJLE.Count == 0)
		{
			jJMBFFJGNJO.PDNJDHNIIGA(BLBAOLKJKLI);
			KBJJNLFNJLE.Add(jJMBFFJGNJO);
			return jJMBFFJGNJO;
		}
		if (KBJJNLFNJLE.Count == 1)
		{
			if (GMHIJKDOPEM())
			{
				ANAKJGIMPON.PPCBHCDODMI(KBJJNLFNJLE.get_Item(0).HJKDOLPNPHK, jJMBFFJGNJO, BLBAOLKJKLI, MEPAEPNDMCE, NGLAEIKDHJO: true, MLEGFKBKHFC: false);
			}
			else
			{
				jJMBFFJGNJO.PDNJDHNIIGA(BLBAOLKJKLI);
				KBJJNLFNJLE.get_Item(0).NEOODAJEGFL(JLDANEKNAAH: false);
			}
			KBJJNLFNJLE.Add(jJMBFFJGNJO);
		}
		else if (KBJJNLFNJLE.Count > 1)
		{
			JJMBFFJGNJO jJMBFFJGNJO2 = KBJJNLFNJLE.Last();
			for (int i = 0; i < KBJJNLFNJLE.Count - 1; i++)
			{
				KBJJNLFNJLE.get_Item(i).NIJCKENBIHJ();
			}
			KBJJNLFNJLE.Clear();
			KBJJNLFNJLE.Add(jJMBFFJGNJO2);
			if (GMHIJKDOPEM())
			{
				ANAKJGIMPON.PPCBHCDODMI(jJMBFFJGNJO2.HJKDOLPNPHK, jJMBFFJGNJO, BLBAOLKJKLI, MEPAEPNDMCE, NGLAEIKDHJO: true, MLEGFKBKHFC: false);
			}
			else
			{
				jJMBFFJGNJO.PDNJDHNIIGA(BLBAOLKJKLI);
				jJMBFFJGNJO2.NEOODAJEGFL(JLDANEKNAAH: false);
			}
			KBJJNLFNJLE.Add(jJMBFFJGNJO);
		}
		CNCHJCGJPNG = true;
		return jJMBFFJGNJO;
	}

	public void CBDBOHBGBKP(string EEOJANDGDGI)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(EEOJANDGDGI))
		{
			return;
		}
		foreach (JJMBFFJGNJO item in engine.MIAELJHKMCK.BJOAGADFGJA)
		{
			PlayableDirector playableDirector = item.HJKDOLPNPHK;
			PlayableAsset playableAsset = playableDirector?.playableAsset;
			if (playableAsset == null)
			{
				continue;
			}
			string value = BIMHIAPDNGO.PIMONAKJDED(EEOJANDGDGI);
			foreach (PlayableBinding output in playableAsset.outputs)
			{
				if (output.streamName.Contains(value))
				{
					playableDirector.SetGenericBinding(output.sourceObject, null);
					LoggerHelper.Info("[AVG3D] 取消绑定 timeline(" + playableAsset.name + ") 上的 " + output.streamName + " 轨道");
				}
			}
		}
	}

	public void ILJOMDDPJKI(GameObject LCMEBCKIGLP, GameObject CMGBGHBDKHN, PlayableDirector ACFBODIHAAH)
	{
		if (engine.IBLHFEPPAHI.MetaData == null)
		{
			return;
		}
		Transform[] componentsInChildren = CMGBGHBDKHN.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (!(transform == CMGBGHBDKHN.transform))
			{
				if (engine.IBLHFEPPAHI.MetaData.FBHDJINEDCI(transform.name))
				{
					transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				if (engine.IBLHFEPPAHI.MetaData.ICMIMAMICNA(transform.name))
				{
					transform.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}
	}

	public bool JNLFKGPKPPN(string KDFPNPBLNAM)
	{
		if (JGEJNDODHIP.FNGCCMMKDEK(KDFPNPBLNAM))
		{
			return true;
		}
		if (KBJJNLFNJLE.Count == 0)
		{
			return true;
		}
		JJMBFFJGNJO jJMBFFJGNJO = KBJJNLFNJLE.Last();
		if (KDFPNPBLNAM.Contains(jJMBFFJGNJO.EDGGCNDMEDE.CMGBGHBDKHN.gameObject.name.Replace("(Clone)", "")))
		{
			return jJMBFFJGNJO.GAGEACEDDFI;
		}
		return true;
	}

	public void FCJBGAAKJKK(PlayableDirector NODBMGAFADJ, string EEOJANDGDGI)
	{
		if (NODBMGAFADJ == null || JGEJNDODHIP.FNGCCMMKDEK(EEOJANDGDGI))
		{
			return;
		}
		GameObject gameObject = engine.IEMJPCPOJKP.JIPOHBMMHEL(EEOJANDGDGI);
		if (gameObject == null)
		{
			return;
		}
		Animator component = gameObject.GetComponent<Animator>();
		if (component == null)
		{
			return;
		}
		PlayableAsset playableAsset = NODBMGAFADJ.playableAsset;
		if (playableAsset == null)
		{
			return;
		}
		foreach (PlayableBinding output in playableAsset.outputs)
		{
			if (output.sourceObject is AnimationTrack && NODBMGAFADJ.GetGenericBinding(output.sourceObject) == component)
			{
				NODBMGAFADJ.SetGenericBinding(output.sourceObject, null);
				LoggerHelper.Info("[AVG3D] UnbindCharacterFromTimeline: " + EEOJANDGDGI + " from track " + output.streamName);
			}
		}
	}

	public static bool NBEONEMJACO(string EFBNCCHMFCE)
	{
		if (!BKGGCDHAFKG(EFBNCCHMFCE))
		{
			return GENDCCHOICC(EFBNCCHMFCE);
		}
		return true;
	}

	public void JMACEELEMPE(string LOFOELMBDBM, string DHMDGHJLEGJ, Action<GameObject, PlayableDirector> FIDMNMMCLJI)
	{
		BHHDLBBDEGA CS_0024_003C_003E8__locals14 = new BHHDLBBDEGA();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.name = LOFOELMBDBM;
		CS_0024_003C_003E8__locals14.modelName = DHMDGHJLEGJ;
		CS_0024_003C_003E8__locals14.onLoaded = FIDMNMMCLJI;
		BIMHIAPDNGO bIMHIAPDNGO = engine?.IBLHFEPPAHI?.MetaData;
		if (bIMHIAPDNGO != null && bIMHIAPDNGO.KAEAGPNFOAK(CS_0024_003C_003E8__locals14.name))
		{
			GameObject gameObject = bIMHIAPDNGO.NNHCCJJNGFH(CS_0024_003C_003E8__locals14.name);
			gameObject.SetActive(value: true);
			NHHDBJAEPHJ(gameObject, CS_0024_003C_003E8__locals14.name, CS_0024_003C_003E8__locals14.modelName, CS_0024_003C_003E8__locals14.onLoaded);
		}
		else
		{
			Singleton<JIHMNDGPNMF>.Instance.FHIJIPKBGAO(CS_0024_003C_003E8__locals14.name, (string path, UnityEngine.Object o, object u) =>
			{
				GameObject pJIBLJBPEAO = (GameObject)o;
				CS_0024_003C_003E8__locals14._003C_003E4__this.NHHDBJAEPHJ(pJIBLJBPEAO, CS_0024_003C_003E8__locals14.name, CS_0024_003C_003E8__locals14.modelName, CS_0024_003C_003E8__locals14.onLoaded);
			});
		}
	}

	public void IJKDIPFBFPP()
	{
		if (KBJJNLFNJLE.Count != 0)
		{
			JJMBFFJGNJO jJMBFFJGNJO = KBJJNLFNJLE.Last();
			if (!jJMBFFJGNJO.EDGGCNDMEDE.EIJJJNEBLLN)
			{
				jJMBFFJGNJO.OHPCLGBHLGI();
			}
		}
	}

	private void DEKPIDPFFNG()
	{
		HGLCINMOEEK.Clear();
		DLAIPIPNFMA.Clear();
	}

	public static bool GENDCCHOICC(string EFBNCCHMFCE)
	{
		if (DLAIPIPNFMA.Count == 0)
		{
			foreach (FKMNILKEKEL item in LKPKEOCIFAI.EDNMADKKMCG.GetList())
			{
				DLAIPIPNFMA.Add(item.KDOFGHLOOCC);
			}
		}
		foreach (string item2 in DLAIPIPNFMA)
		{
			if (EFBNCCHMFCE.StartsWith(item2) || item2.StartsWith(EFBNCCHMFCE))
			{
				return true;
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(KNCNKMKFHKD))]
	public IEnumerator LDLFOGLCEPN(AVG3DThread NFDFJIEKDMG, List<MLAFDGOEEII> AMKECDIKOCK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KNCNKMKFHKD(0)
		{
			_003C_003E4__this = this,
			currentTread = NFDFJIEKDMG,
			tlCommandList = AMKECDIKOCK
		};
	}

	public bool CHMEIDJCPML(PlayableDirector NODBMGAFADJ, string EEOJANDGDGI)
	{
		if (NODBMGAFADJ == null || JGEJNDODHIP.FNGCCMMKDEK(EEOJANDGDGI))
		{
			return false;
		}
		GameObject gameObject = engine.IEMJPCPOJKP.JIPOHBMMHEL(EEOJANDGDGI);
		if (gameObject == null)
		{
			return false;
		}
		Animator component = gameObject.GetComponent<Animator>();
		if (component == null)
		{
			return false;
		}
		PlayableAsset playableAsset = NODBMGAFADJ.playableAsset;
		if (playableAsset == null)
		{
			return false;
		}
		foreach (PlayableBinding output in playableAsset.outputs)
		{
			if (output.sourceObject is AnimationTrack && NBEONEMJACO(output.streamName) && NODBMGAFADJ.GetGenericBinding(output.sourceObject) == component)
			{
				return true;
			}
		}
		return false;
	}

	public static bool BKGGCDHAFKG(string EFBNCCHMFCE)
	{
		if (HGLCINMOEEK.Count == 0)
		{
			foreach (EOICOPLMKAL item in Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL)
			{
				HGLCINMOEEK.Add(item.GOPBIHCCKAD.KDOFGHLOOCC);
			}
			foreach (EOICOPLMKAL item2 in Singleton<JPNCPBHPNLA>.Instance.FGCOOENKMJA())
			{
				HGLCINMOEEK.Add(item2.GOPBIHCCKAD.KDOFGHLOOCC);
			}
		}
		foreach (string item3 in HGLCINMOEEK)
		{
			if (EFBNCCHMFCE.StartsWith(item3) || item3.StartsWith(EFBNCCHMFCE))
			{
				return true;
			}
		}
		return false;
	}

	internal void JNGEEGEOFCI()
	{
		foreach (JJMBFFJGNJO item in KBJJNLFNJLE)
		{
			item.GBEFJFIPPFH();
		}
	}

	private void NHHDBJAEPHJ(GameObject PJIBLJBPEAO, string LOFOELMBDBM, string DHMDGHJLEGJ, Action<GameObject, PlayableDirector> FIDMNMMCLJI)
	{
		if (this == null || engine == null || AFCNKFAELJK == null)
		{
			if (PJIBLJBPEAO != null)
			{
				LoggerHelper.Info("AVG3d CreateTimelineAndUpdateClip discard timeline, AVG3D system destroyed. " + LOFOELMBDBM);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PJIBLJBPEAO);
			}
			return;
		}
		if (PJIBLJBPEAO == null)
		{
			LoggerHelper.Error("AVG3d CreateTimelineAndUpdateClip Load timeline == null. " + LOFOELMBDBM);
			FIDMNMMCLJI(null, null);
			return;
		}
		GameObject gameObject = engine.IEMJPCPOJKP.JIPOHBMMHEL(DHMDGHJLEGJ);
		if (!JGEJNDODHIP.FNGCCMMKDEK(DHMDGHJLEGJ) && gameObject == null)
		{
			LoggerHelper.Info("AVG3d CreateTimelineAndUpdateClip Load targetGun == null. " + DHMDGHJLEGJ);
		}
		PJIBLJBPEAO.transform.SetParent(engine.MIAELJHKMCK.transform);
		Transform transform = PJIBLJBPEAO.transform.Find("Camera");
		if (transform != null)
		{
			transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		PlayableDirector component = PJIBLJBPEAO.GetComponent<PlayableDirector>();
		component.KJKHOEOBEPE(JLDANEKNAAH: true);
		foreach (TrackAsset rootTrack in (component.playableAsset as TimelineAsset).GetRootTracks())
		{
			if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.GFPGACKJAIG(rootTrack.name))
			{
				LoggerHelper.Info("CheckPlayedStreamName : " + rootTrack.name);
				rootTrack.muted = false;
				continue;
			}
			if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.LNCNFHAEDLM(rootTrack.name))
			{
				LoggerHelper.Info("CheckMutedStreamName : " + rootTrack.name);
				rootTrack.muted = true;
				continue;
			}
			foreach (TrackAsset childTrack in rootTrack.GetChildTracks())
			{
				if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.GFPGACKJAIG(childTrack.name))
				{
					LoggerHelper.Info("CheckPlayedStreamName : " + childTrack.name);
					childTrack.muted = false;
				}
				else if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.LNCNFHAEDLM(childTrack.name))
				{
					LoggerHelper.Info("CheckMutedStreamName : " + childTrack.name);
					childTrack.muted = true;
				}
			}
		}
		foreach (PlayableBinding output in component.playableAsset.outputs)
		{
			if (!(output.sourceObject is AnimationTrack animationTrack))
			{
				continue;
			}
			if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.GFPGACKJAIG(output.streamName))
			{
				LoggerHelper.Info("CheckPlayedStreamName animationTrack : " + output.streamName);
				animationTrack.muted = false;
			}
			else if (engine.IBLHFEPPAHI.MetaData != null && engine.IBLHFEPPAHI.MetaData.LNCNFHAEDLM(output.streamName))
			{
				LoggerHelper.Info("CheckMutedStreamName animationTrack : " + output.streamName);
				animationTrack.muted = true;
				continue;
			}
			if (output.streamName.Equals("Character"))
			{
				TimelineClip[] array = animationTrack.GetClips().ToArray();
				for (int i = 0; i < array.Count(); i++)
				{
					TimelineClip timelineClip = array[i];
					if (timelineClip.displayName.Contains('{') && timelineClip.displayName.Contains('}') && timelineClip.asset is AnimationPlayableAsset animationPlayableAsset && gameObject != null)
					{
						AnimationClip clip = Singleton<JIHMNDGPNMF>.Instance.BDLNFCAACPI(gameObject.name.Replace("(Clone)", ""), timelineClip.displayName);
						animationPlayableAsset.clip = clip;
					}
				}
			}
			else
			{
				if (!output.streamName.Equals("Camera") && !output.streamName.Contains("Camera_"))
				{
					continue;
				}
				TimelineClip[] array2 = animationTrack.GetClips().ToArray();
				for (int j = 0; j < array2.Count(); j++)
				{
					TimelineClip timelineClip2 = array2[j];
					if (timelineClip2.displayName.Contains('{') && timelineClip2.displayName.Contains('}') && timelineClip2.asset is AnimationPlayableAsset animationPlayableAsset2 && gameObject != null)
					{
						AnimationClip clip2 = Singleton<JIHMNDGPNMF>.Instance.BDLNFCAACPI(gameObject.name.Replace("(Clone)", ""), timelineClip2.displayName);
						animationPlayableAsset2.clip = clip2;
					}
				}
			}
		}
		FIDMNMMCLJI(PJIBLJBPEAO, component);
	}

	public bool GMHIJKDOPEM()
	{
		if (engine.IBLHFEPPAHI.MetaData != null)
		{
			return engine.IBLHFEPPAHI.MetaData.CGKAGBHOMPH;
		}
		return false;
	}
}
