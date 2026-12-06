using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Barrack.TimelineTool;
using Barrack.TimelineTool.BarrackTimelineCamera;
using CommonFrameWork;
using Framework.Model;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using Sirenix.Utilities;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;

[AddComponentMenu("FBM/InteractManager")]
[DisallowMultipleComponent]
public class FacilityBarrackModelInteractManager : BarrackManagerBase
{
	[CompilerGenerated]
	private sealed class BOIJGEGCEPN
	{
		public TimelineClip[] tmpTimelineClips;

		public float displayClipLength;

		public AnimationClip displayClip;

		public FacilityBarrackModelInteractManager _003C_003E4__this;

		public int interactionVersion;

		public GameObject modelGameObject;

		public bool useOwnedVoice;

		public PlayableDirector voiceDirector;

		public float trackLength;

		internal void ODACDCDNGML(long l)
		{
			if (_003C_003E4__this.EKJLJMFOMOL(interactionVersion, modelGameObject, useOwnedVoice))
			{
				if (_003C_003E4__this.FacilityBarrackModelTimelineState == MLGDLPGIOHC.Playing)
				{
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(FFNJFLLKPJB.BarrackIdle.ToString());
				}
				_003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Stop;
				if (!(null == displayClip))
				{
					_003C_003E4__this.PHNIDPPOFLD();
					_003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: true);
				}
			}
		}

		internal void GMDNLHAOEDG(long l)
		{
			if (_003C_003E4__this.EKJLJMFOMOL(interactionVersion, modelGameObject, useOwnedVoice))
			{
				_003C_003E4__this.MEAGPHBAJJK?.Invoke(0L);
				_003C_003E4__this.MEAGPHBAJJK = null;
				_003C_003E4__this.ACHEIIKOHOG(_003C_003E4__this.CurInteractData);
			}
		}

		internal void DNJJFJBFJGF()
		{
			TimelineClip timelineClip = tmpTimelineClips[1];
			timelineClip.duration = displayClipLength;
			if (timelineClip.asset is AnimationPlayableAsset animationPlayableAsset)
			{
				animationPlayableAsset.clip = displayClip;
			}
			TimelineClip timelineClip2 = tmpTimelineClips[0];
			AnimatorStateInfo currentAnimatorStateInfo = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LGFMNPMFJMC.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.shortNameHash == Animator.StringToHash(FFNJFLLKPJB.BarrackIdle.ToString()))
			{
				float num = Mathf.Repeat(currentAnimatorStateInfo.normalizedTime, 1f) * currentAnimatorStateInfo.length;
				timelineClip2.start = 0.0;
				timelineClip2.clipIn = num;
				if (timelineClip2.asset is AnimationPlayableAsset animationPlayableAsset2)
				{
					animationPlayableAsset2.clip = _003C_003E4__this.JNMLHOMLNEE;
				}
				float a = _003C_003E4__this.JNMLHOMLNEE.length - num;
				timelineClip2.duration = Mathf.Min(a, _003C_003E4__this.clipOffset0);
				timelineClip.start = 0.0;
			}
			else
			{
				timelineClip2.duration = 0.0;
				timelineClip.start = 0.0;
			}
			TimelineClip timelineClip3 = tmpTimelineClips[2];
			timelineClip3.start = timelineClip.end - (double)_003C_003E4__this.clipOffset;
			timelineClip3.clipIn = _003C_003E4__this.JNMLHOMLNEE.length - _003C_003E4__this.clipOffset;
			timelineClip3.duration = _003C_003E4__this.clipOffset;
			if (timelineClip3.asset is AnimationPlayableAsset animationPlayableAsset3)
			{
				animationPlayableAsset3.clip = _003C_003E4__this.JNMLHOMLNEE;
				_003C_003E4__this.DDBJKNFBCCM(timelineClip3.end);
			}
			_003C_003E4__this.AnimPlayableDirector.RebuildGraph();
		}

		internal void FCJGAJFHFEM(long l)
		{
			if (_003C_003E4__this.EKJLJMFOMOL(interactionVersion, modelGameObject, useOwnedVoice, BHAHNPPADDP: true) && !(voiceDirector == null) && !(null == displayClip))
			{
				if (null != _003C_003E4__this.OEALJDGBEHO)
				{
					_003C_003E4__this.OEALJDGBEHO.time = trackLength;
				}
				_003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Playing;
				if (!useOwnedVoice)
				{
					CriWareAudioController.NIFKNICFMKK();
				}
				if (null == _003C_003E4__this.AnimPlayableDirector)
				{
					_003C_003E4__this.AEOCJGOEJGN();
				}
				DNJJFJBFJGF();
				_003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: false);
				_003C_003E4__this.OOLDAHIIJGN(_003C_003E4__this.CurInteractData);
				_003C_003E4__this.AnimPlayableDirector.Play();
			}
		}

		public BOIJGEGCEPN()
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
	private sealed class IHIMFILGBKO
	{
		public FacilityBarrackModelInteractManager _003C_003E4__this;

		public int interactionVersion;

		public GameObject modelGameObject;

		public bool useOwnedVoice;

		public PlayableDirector voiceDirector;

		public bool hasCameraInTimeline;

		internal void EJDILHDEPJO(long l)
		{
			if (!_003C_003E4__this.EKJLJMFOMOL(interactionVersion, modelGameObject, useOwnedVoice))
			{
				return;
			}
			_003C_003E4__this.MEAGPHBAJJK?.Invoke(0L);
			_003C_003E4__this.MEAGPHBAJJK = null;
			if (!_003C_003E4__this.BOMJFEOJBMD(_003C_003E4__this.CurInteractData))
			{
				_003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Stop;
				if (_003C_003E4__this.FOONEFDNIBD && BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO != BBBNMHJHDJO.LookAt.ToString())
				{
					BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO: true, 0u, DGDBIPPOGCN: false);
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(FFNJFLLKPJB.BarrackIdle.ToString());
				}
			}
			_003C_003E4__this.ACHEIIKOHOG(_003C_003E4__this.CurInteractData);
		}

		internal void JEPPPIMJPGE(long l)
		{
			if (_003C_003E4__this.EKJLJMFOMOL(interactionVersion, modelGameObject, useOwnedVoice, BHAHNPPADDP: true) && !(voiceDirector == null))
			{
				if (!_003C_003E4__this.FOONEFDNIBD)
				{
					_003C_003E4__this.MOBIPNEJKOB(_003C_003E4__this.PIKGOEEGEFD);
				}
				if (hasCameraInTimeline && _003C_003E4__this.FOONEFDNIBD)
				{
					_003C_003E4__this.HMONOPHLILK();
				}
				_003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: false);
				_003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Playing;
				if (!useOwnedVoice)
				{
					CriWareAudioController.NIFKNICFMKK();
				}
				if (_003C_003E4__this.PlayableDirector != null)
				{
					_003C_003E4__this.PlayableDirector.gameObject.SetActive(value: true);
				}
				_003C_003E4__this.KINGMMNFNEF(_003C_003E4__this.PlayableDirector);
				if (_003C_003E4__this.PlayableDirector != null)
				{
					_003C_003E4__this.PlayableDirector.Play();
				}
				_003C_003E4__this.OOLDAHIIJGN(_003C_003E4__this.CurInteractData);
			}
		}

		public IHIMFILGBKO()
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

		internal void COMLDFJFFAA(long l)
		{
			if (!_003C_003E4__this.EKJLJMFOMOL(interactionVersion, modelGameObject, useOwnedVoice) || !(null != _003C_003E4__this.PlayableDirector))
			{
				return;
			}
			_003C_003E4__this.PHNIDPPOFLD();
			if (!_003C_003E4__this.BOMJFEOJBMD(_003C_003E4__this.CurInteractData))
			{
				if (_003C_003E4__this.FacilityBarrackModelTimelineState == MLGDLPGIOHC.Playing)
				{
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(FFNJFLLKPJB.BarrackIdle.ToString());
				}
				_003C_003E4__this.GHHKFEMNEGL(AIHNDAKLADB: false);
				_003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: true);
				if (_003C_003E4__this.FOONEFDNIBD && BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO != BBBNMHJHDJO.LookAt.ToString())
				{
					BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO: true, 0u, DGDBIPPOGCN: false);
				}
			}
			_003C_003E4__this.OBDBNNJGOEP();
		}
	}

	public bool TestReset;

	public MLGDLPGIOHC FacilityBarrackModelTimelineState;

	public PlayableDirector AnimPlayableDirector;

	public PlayableDirector PlayableDirector;

	public EMPGCFDEPAD CurInteractData;

	public GameObject CurPlayTimelineObj;

	public bool EditorTouchEnabled = true;

	private FacilityBarrackModelInterval CGLFAMJNGED;

	private Dictionary<string, List<UnityEngine.Object>> FGFCMBNBBBP = new Dictionary<string, List<UnityEngine.Object>>();

	private IDisposable HMLHJMLPMAJ;

	private bool FOONEFDNIBD;

	private List<uint> IEGJNFJKJBG;

	private EOICOPLMKAL HFFBNOLPGEK;

	private ModelBonesGroup JOMOBEMCGHL;

	private ModelLgpBehaviour IEACMKBNCLB;

	private AnimationClip JNMLHOMLNEE;

	private List<AnimationClip> DGLHFOMBFJI;

	public float clipOffset0 = 0.4f;

	public float clipOffset = 0.5f;

	private IDisposable IFBNKIHCEAC;

	private IDisposable JLKBPLCDDFF;

	private Action<long> MEAGPHBAJJK;

	private GameObject AFEMFOIDIEC;

	private bool JEENIGGENFF;

	private int FFPKGLJEKAF;

	private EMPGCFDEPAD[] EAMGOKHNNAN;

	private BarrackTimelineResetIdleMaker OEALJDGBEHO;

	private bool POKOHKJLOPH;

	private APMHPLNBHFO MEOBMIFPMBH;

	private bool PIKGOEEGEFD;

	private bool GIPIEKABMIK;

	private IDisposable MOCPJCIGMDM;

	private IDisposable BAMGENMLPCF;

	private IDisposable HMNEDKMPOPO;

	public void HNENPLKLOCN(bool PNPGCIHOOEP = false)
	{
		BGKNPAPFDKB(PNPGCIHOOEP, OPAGAOPBBKL: true);
	}

	public void HNFFDPMDCOG(EMPGCFDEPAD BDOOFDPDKJC, bool MJILMANNECM)
	{
		JBBJADLOCNL(PNPGCIHOOEP: true);
		JKODJFHKKPB(BDOOFDPDKJC, MJILMANNECM);
	}

	private bool HBBNJLOIILM(EMPGCFDEPAD BDOOFDPDKJC)
	{
		bool flag = false;
		if (BDOOFDPDKJC.CHNGIMPJNKH.Length == 0)
		{
			flag = true;
		}
		else
		{
			uint num = (uint)HFFBNOLPGEK.HBOMEDFIFIM;
			uint num2 = HFFBNOLPGEK.GOOJKACKHMK.HGMCBKNLAEM.BJBBGOFLBJE;
			if (num2 != 0)
			{
				MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(num2);
				if (dataById != null)
				{
					num = ((dataById.CHNGIMPJNKH == 0) ? dataById.IHCHOJFOAAJ : dataById.CHNGIMPJNKH);
				}
			}
			for (int i = 0; i < BDOOFDPDKJC.CHNGIMPJNKH.Length; i++)
			{
				if (BDOOFDPDKJC.CHNGIMPJNKH[i] != 0 && num == BDOOFDPDKJC.CHNGIMPJNKH[i])
				{
					flag = true;
					break;
				}
			}
		}
		bool flag2 = true;
		string text = BDOOFDPDKJC.INIDHDIFELN;
		if (!text.IsNullOrWhitespace())
		{
			string[] array = text.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			float[] array2 = new float[2]
			{
				Convert.ToSingle(array[0]),
				Convert.ToSingle(array[1])
			};
			if (array2[0] > array2[1])
			{
				ref float reference = ref array2[0];
				ref float reference2 = ref array2[1];
				float num3 = array2[1];
				float num4 = array2[0];
				reference = num3;
				reference2 = num4;
			}
			float num5 = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MOEADILOOKO();
			flag2 = num5 >= array2[0] && num5 <= array2[1];
		}
		bool flag3 = true;
		string text2 = BDOOFDPDKJC.EFBAGMDJHEE;
		if (!text2.IsNullOrWhitespace())
		{
			string[] array3 = text2.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			float[] array4 = new float[2]
			{
				Convert.ToSingle(array3[0]),
				Convert.ToSingle(array3[1])
			};
			if (array4[0] > array4[1])
			{
				ref float reference = ref array4[0];
				ref float reference3 = ref array4[1];
				float num4 = array4[1];
				float num3 = array4[0];
				reference = num4;
				reference3 = num3;
			}
			float num6 = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PIDKMPDBNEH();
			flag3 = num6 >= array4[0] && num6 <= array4[1];
		}
		bool flag4 = true;
		string text3 = BDOOFDPDKJC.FPMDJCJLLFN;
		string text4 = BDOOFDPDKJC.EBPCPPNNFLF;
		if (!text3.IsNullOrWhitespace() || !text4.IsNullOrWhitespace())
		{
			Vector2 vector = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.ADJKIOMPAON();
			float t = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GHAHGMNGGDH();
			t = Mathf.Repeat(t, 360f);
			float y = vector.y;
			bool flag5 = true;
			if (!text3.IsNullOrWhitespace())
			{
				string[] array5 = text3.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array5.Length < 2)
				{
					Debug.LogError($"gun_performance表格，barrack_interact页，id为：{BDOOFDPDKJC.DAHPEOMBIBP}的camera_x字段格式错误（请检查是不是变成了货币）");
				}
				else
				{
					float[] array6 = new float[2]
					{
						Convert.ToSingle(array5[0]),
						Convert.ToSingle(array5[1])
					};
					bool flag6 = t - array6[0] > 360f;
					bool flag7 = array6[1] - t > 360f;
					if (flag6 | flag7)
					{
						if (flag6)
						{
							t -= 360f;
						}
						if (flag7)
						{
							t += 360f;
						}
					}
					flag5 = t >= array6[0] && t <= array6[1];
				}
			}
			bool flag8 = true;
			if (!text4.IsNullOrWhitespace())
			{
				string[] array7 = text4.Split(FOLNGIKNDAM.DLOCGCPIOLD);
				if (array7.Length < 2)
				{
					Debug.LogError($"gun_performance表格，barrack_interact页，id为：{BDOOFDPDKJC.DAHPEOMBIBP}的camera_y字段格式错误（请检查是不是变成了货币）");
				}
				else
				{
					float[] array8 = new float[2]
					{
						Convert.ToSingle(array7[0]),
						Convert.ToSingle(array7[1])
					};
					flag8 = y >= array8[0] && y <= array8[1];
				}
			}
			flag4 = flag5 & flag8;
		}
		return flag & flag2 & flag3 & flag4;
	}

	private void KINGMMNFNEF(PlayableDirector GJLMNAGABCP)
	{
		if (null == GJLMNAGABCP || null == GJLMNAGABCP.playableAsset)
		{
			return;
		}
		foreach (PlayableBinding output in GJLMNAGABCP.playableAsset.outputs)
		{
			if (null != output.sourceObject && output.sourceObject.GetType() == typeof(BarrackTimelineDestroyObjTrack))
			{
				UnityEngine.Object genericBinding = GJLMNAGABCP.GetGenericBinding(output.sourceObject);
				CIBHGEBJFMI(GJLMNAGABCP.gameObject.name, genericBinding);
			}
		}
	}

	public void CAFFMANBOHO()
	{
		MOCPJCIGMDM?.Dispose();
		BAMGENMLPCF?.Dispose();
		HMNEDKMPOPO?.Dispose();
	}

	private void OOLDAHIIJGN(EMPGCFDEPAD BDOOFDPDKJC)
	{
		if (IEGJNFJKJBG == null)
		{
			IEGJNFJKJBG = new List<uint>();
		}
		if (!IEGJNFJKJBG.Contains(BDOOFDPDKJC.DAHPEOMBIBP) && BDOOFDPDKJC.HPPOAIFKDBH == 0)
		{
			IEGJNFJKJBG.Add(BDOOFDPDKJC.DAHPEOMBIBP);
		}
	}

	private int NIELKKPBCGE(PlayableDirector DGHDEHALJAN, GameObject AGFOOEIJDHF, bool NPHKNLKBDBF)
	{
		AFEMFOIDIEC = AGFOOEIJDHF;
		JEENIGGENFF = NPHKNLKBDBF;
		CriAtomVoiceOwner criAtomVoiceOwner = DGHDEHALJAN.GetComponent<CriAtomVoiceOwner>();
		if (criAtomVoiceOwner == null)
		{
			criAtomVoiceOwner = DGHDEHALJAN.gameObject.AddComponent<CriAtomVoiceOwner>();
		}
		criAtomVoiceOwner.Owner = (NPHKNLKBDBF ? AGFOOEIJDHF : null);
		criAtomVoiceOwner.enabled = NPHKNLKBDBF;
		return ++FFPKGLJEKAF;
	}

	public void BGHJLCCKBDB(GameObject AGFOOEIJDHF)
	{
		if ((object)AGFOOEIJDHF != AFEMFOIDIEC)
		{
			CriWareAudioController.JDJAIPDKAJB(AGFOOEIJDHF);
		}
		else
		{
			CNMIIGPMJFL();
		}
	}

	private void GFHMHCDDGCA(AnimationClip LPGLJLFKGKP)
	{
		if (!(null == LPGLJLFKGKP))
		{
			if (DGLHFOMBFJI == null)
			{
				DGLHFOMBFJI = new List<AnimationClip>();
			}
			DGLHFOMBFJI.Add(LPGLJLFKGKP);
		}
	}

	private void OBDBNNJGOEP()
	{
		PlayableDirector.time = PlayableDirector.duration;
		if (null != PlayableDirector.gameObject)
		{
			PlayableDirector component = PlayableDirector.GetComponent<PlayableDirector>();
			if (null != component)
			{
				FEBFGMODJPK.CBBIOKLAKDP(component);
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PlayableDirector.gameObject);
			}
		}
		PlayableDirector = null;
	}

	private void OLFPNOHCKNO(bool HAGLNLAFGNA)
	{
		if (BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GNLFHNKLIOE().Equals(HAGLNLAFGNA))
		{
			return;
		}
		BarrackCharacterTouchController barrackCharacterTouchController = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PAMFMLPHAKK;
		if (null == barrackCharacterTouchController)
		{
			return;
		}
		bool flag = barrackCharacterTouchController.OMFEHFCOJCD - barrackCharacterTouchController.LookAtThreshold < Mathf.Epsilon;
		if (HAGLNLAFGNA)
		{
			if (flag)
			{
				BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.OLFPNOHCKNO(NMBFAHLNFFF: true);
			}
			GJIEOKEBCDF(NMBFAHLNFFF: true);
		}
		else
		{
			BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.OLFPNOHCKNO(NMBFAHLNFFF: false);
			GJIEOKEBCDF(NMBFAHLNFFF: false);
		}
	}

	private void IGPLKOAMICI()
	{
		if (FOONEFDNIBD && FacilityBarrackModelTimelineState != MLGDLPGIOHC.Playing && (CurInteractData == null || ((CurInteractData.GKOJBHNLDEI == null || CurInteractData.GKOJBHNLDEI.Length <= 0) && CurInteractData.HPPOAIFKDBH == 0)))
		{
			FacilityBarrackModelTimelineState = MLGDLPGIOHC.Stop;
			MELLBHMPEDF();
			CGLFAMJNGED = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ?.LLJMDMEOLKJ?.GetComponent<FacilityBarrackModelInterval>();
			if (null != CGLFAMJNGED)
			{
				CGLFAMJNGED.IDOJMDGPIGG(0f);
			}
		}
	}

	private EMPGCFDEPAD GPDOMCAOMAB(List<uint> CJNGNFKPNBF)
	{
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (uint item in CJNGNFKPNBF)
		{
			repeatedField.Add(item);
		}
		return GPDOMCAOMAB(repeatedField);
	}

	private void OnDestroy()
	{
		JINDJLMAKKH();
	}

	public bool HNOBPEFKMDE()
	{
		if (FacilityBarrackModelTimelineState == MLGDLPGIOHC.Stop || FacilityBarrackModelTimelineState == MLGDLPGIOHC.Waiting)
		{
			return false;
		}
		if (CurInteractData == null)
		{
			return false;
		}
		if (CurInteractData.GHGCCFOPMOP && FacilityBarrackModelTimelineState == MLGDLPGIOHC.Playing)
		{
			return true;
		}
		return false;
	}

	private void LMMJCGCFOAC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(31001u, EFNGBHDIAMK);
		Singleton<MessageSystemEx>.Instance.AddListener(31002u, PKECJAGGODP);
	}

	private bool BOMJFEOJBMD(EMPGCFDEPAD EBFPIMBCJIN)
	{
		return EBFPIMBCJIN.GKOJBHNLDEI.Count > 0;
	}

	private void PKECJAGGODP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		CGLFAMJNGED = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ.GetComponent<FacilityBarrackModelInterval>();
		if (null == CGLFAMJNGED)
		{
			return;
		}
		HCDHDIEDHGC hCDHDIEDHGC = (HCDHDIEDHGC)DKMPBDOFJNA.PGLIFEADPLM;
		bool oBBBHOGCEPM = false;
		if (hCDHDIEDHGC.LCHDHKPOFMB != null)
		{
			oBBBHOGCEPM = (bool)hCDHDIEDHGC.LCHDHKPOFMB;
		}
		if (NCIMAKJCNEH(oBBBHOGCEPM))
		{
			CurInteractData = JDEHAJLNBMJ(hCDHDIEDHGC.EOJOPBFNMGA);
			if (CurInteractData != null)
			{
				bool flag = BPCEFNCMEFE();
				POKOHKJLOPH = flag && CurInteractData.BLNAOJMECEA <= 0.10100000351667404;
			}
		}
	}

	[CompilerGenerated]
	private void MPFLCMLFDME(float PPOHPBNCOJC)
	{
		IGPLKOAMICI();
	}

	private void GGDELMMMJLN()
	{
		BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.GGDELMMMJLN();
	}

	private void AEOCJGOEJGN()
	{
		string lJOKKHADJFE = "BarrackTimeline/BarrackTimeline";
		CurPlayTimelineObj = Singleton<JIHMNDGPNMF>.Instance.JLBDBEKGABD(lJOKKHADJFE, transform);
		AnimPlayableDirector = CurPlayTimelineObj.GetComponent<PlayableDirector>();
		CGHNFICKFND();
	}

	public void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			LMMJCGCFOAC();
		}
	}

	private void CEMHPJGGHMC()
	{
		BOIJGEGCEPN CS_0024_003C_003E8__locals58 = new BOIJGEGCEPN();
		CS_0024_003C_003E8__locals58._003C_003E4__this = this;
		PADGGGDJECG(PNPGCIHOOEP: true, OPAGAOPBBKL: false);
		if (null == AnimPlayableDirector)
		{
			AEOCJGOEJGN();
		}
		if (null == AnimPlayableDirector)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(HFFBNOLPGEK.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		string text = dataById.HACANAMJBIG;
		CS_0024_003C_003E8__locals58.displayClip = Singleton<JIHMNDGPNMF>.Instance.PHPLBPIHNEF(text, string.Format(CurInteractData.GCMLKHLELJG, text));
		GFHMHCDDGCA(CS_0024_003C_003E8__locals58.displayClip);
		CS_0024_003C_003E8__locals58.displayClipLength = 0f;
		if (null == CS_0024_003C_003E8__locals58.displayClip)
		{
			CS_0024_003C_003E8__locals58.displayClipLength = 0f;
		}
		else
		{
			CS_0024_003C_003E8__locals58.displayClipLength = CS_0024_003C_003E8__locals58.displayClip.length;
		}
		CS_0024_003C_003E8__locals58.trackLength = CS_0024_003C_003E8__locals58.displayClipLength;
		CS_0024_003C_003E8__locals58.modelGameObject = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ;
		CS_0024_003C_003E8__locals58.useOwnedVoice = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.OHDAOPDBDEJ;
		CS_0024_003C_003E8__locals58.interactionVersion = NIELKKPBCGE(AnimPlayableDirector, CS_0024_003C_003E8__locals58.modelGameObject, CS_0024_003C_003E8__locals58.useOwnedVoice);
		CS_0024_003C_003E8__locals58.voiceDirector = AnimPlayableDirector;
		CS_0024_003C_003E8__locals58.tmpTimelineClips = new TimelineClip[3];
		foreach (PlayableBinding output in AnimPlayableDirector.playableAsset.outputs)
		{
			if (null == output.sourceObject || output.sourceObject.GetType() != typeof(AnimationTrack))
			{
				continue;
			}
			AnimationTrack animationTrack = (AnimationTrack)output.sourceObject;
			AnimPlayableDirector.SetGenericBinding(output.sourceObject, CS_0024_003C_003E8__locals58.modelGameObject);
			foreach (TimelineClip clip in animationTrack.GetClips())
			{
				if (clip.asset is AnimationPlayableAsset animationPlayableAsset && TestReset)
				{
					animationPlayableAsset.clip = null;
				}
				if (clip.displayName == "BarrackAnim")
				{
					CS_0024_003C_003E8__locals58.tmpTimelineClips[1] = clip;
				}
				else if (clip.displayName == "BarrackIdle")
				{
					if (CS_0024_003C_003E8__locals58.tmpTimelineClips[0] == null)
					{
						CS_0024_003C_003E8__locals58.tmpTimelineClips[0] = clip;
					}
					CS_0024_003C_003E8__locals58.tmpTimelineClips[2] = clip;
				}
			}
		}
		FacilityBarrackModelTimelineState = MLGDLPGIOHC.Waiting;
		HLEECEGHKJD(CurInteractData.EJEAFLAIJLG);
		IFBNKIHCEAC = Observable.Timer(TimeSpan.FromSeconds(CurInteractData.BLNAOJMECEA)).Subscribe((long l) =>
		{
			if (CS_0024_003C_003E8__locals58._003C_003E4__this.EKJLJMFOMOL(CS_0024_003C_003E8__locals58.interactionVersion, CS_0024_003C_003E8__locals58.modelGameObject, CS_0024_003C_003E8__locals58.useOwnedVoice, BHAHNPPADDP: true) && !(CS_0024_003C_003E8__locals58.voiceDirector == null) && !(null == CS_0024_003C_003E8__locals58.displayClip))
			{
				if (null != CS_0024_003C_003E8__locals58._003C_003E4__this.OEALJDGBEHO)
				{
					CS_0024_003C_003E8__locals58._003C_003E4__this.OEALJDGBEHO.time = CS_0024_003C_003E8__locals58.trackLength;
				}
				CS_0024_003C_003E8__locals58._003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Playing;
				if (!CS_0024_003C_003E8__locals58.useOwnedVoice)
				{
					CriWareAudioController.NIFKNICFMKK();
				}
				if (null == CS_0024_003C_003E8__locals58._003C_003E4__this.AnimPlayableDirector)
				{
					CS_0024_003C_003E8__locals58._003C_003E4__this.AEOCJGOEJGN();
				}
				CS_0024_003C_003E8__locals58.DNJJFJBFJGF();
				CS_0024_003C_003E8__locals58._003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals58._003C_003E4__this.OOLDAHIIJGN(CS_0024_003C_003E8__locals58._003C_003E4__this.CurInteractData);
				CS_0024_003C_003E8__locals58._003C_003E4__this.AnimPlayableDirector.Play();
			}
		});
		MEAGPHBAJJK = (long l) =>
		{
			if (CS_0024_003C_003E8__locals58._003C_003E4__this.EKJLJMFOMOL(CS_0024_003C_003E8__locals58.interactionVersion, CS_0024_003C_003E8__locals58.modelGameObject, CS_0024_003C_003E8__locals58.useOwnedVoice))
			{
				if (CS_0024_003C_003E8__locals58._003C_003E4__this.FacilityBarrackModelTimelineState == MLGDLPGIOHC.Playing)
				{
					BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(FFNJFLLKPJB.BarrackIdle.ToString());
				}
				CS_0024_003C_003E8__locals58._003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Stop;
				if (!(null == CS_0024_003C_003E8__locals58.displayClip))
				{
					CS_0024_003C_003E8__locals58._003C_003E4__this.PHNIDPPOFLD();
					CS_0024_003C_003E8__locals58._003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: true);
				}
			}
		};
		JLKBPLCDDFF = Observable.Timer(TimeSpan.FromSeconds((double)CS_0024_003C_003E8__locals58.trackLength + CurInteractData.BLNAOJMECEA)).Subscribe((long l) =>
		{
			if (CS_0024_003C_003E8__locals58._003C_003E4__this.EKJLJMFOMOL(CS_0024_003C_003E8__locals58.interactionVersion, CS_0024_003C_003E8__locals58.modelGameObject, CS_0024_003C_003E8__locals58.useOwnedVoice))
			{
				CS_0024_003C_003E8__locals58._003C_003E4__this.MEAGPHBAJJK?.Invoke(0L);
				CS_0024_003C_003E8__locals58._003C_003E4__this.MEAGPHBAJJK = null;
				CS_0024_003C_003E8__locals58._003C_003E4__this.ACHEIIKOHOG(CS_0024_003C_003E8__locals58._003C_003E4__this.CurInteractData);
			}
		});
	}

	private PCKECABHCAJ CGCNFNHJMHK(NKMLDIEEAHL EOJOPBFNMGA)
	{
		PCKECABHCAJ result = PCKECABHCAJ.None;
		switch (EOJOPBFNMGA)
		{
		case NKMLDIEEAHL.Head:
			result = PCKECABHCAJ.Head;
			break;
		case NKMLDIEEAHL.Weapon:
			result = PCKECABHCAJ.Weapon;
			break;
		case NKMLDIEEAHL.Chest:
			result = PCKECABHCAJ.Chest;
			break;
		case NKMLDIEEAHL.Root_M:
			result = PCKECABHCAJ.Buttocks;
			break;
		case NKMLDIEEAHL.Toe1:
			result = PCKECABHCAJ.LeftLeg;
			break;
		case NKMLDIEEAHL.Toe2:
			result = PCKECABHCAJ.RightLeg;
			break;
		case NKMLDIEEAHL.InteractiveObject1:
			result = PCKECABHCAJ.InteractiveObject1;
			break;
		case NKMLDIEEAHL.InteractiveObject2:
			result = PCKECABHCAJ.InteractiveObject2;
			break;
		case NKMLDIEEAHL.InteractiveObject3:
			result = PCKECABHCAJ.InteractiveObject3;
			break;
		default:
			LoggerHelper.Error("[Oss] 未定义的类型!");
			break;
		case NKMLDIEEAHL.None:
		case NKMLDIEEAHL.Collider:
		case NKMLDIEEAHL.Idle:
		case NKMLDIEEAHL.Interval:
		case NKMLDIEEAHL.Ahead:
		case NKMLDIEEAHL.Max:
			break;
		}
		return result;
	}

	private void CIBHGEBJFMI(string APEDFLNAADO, UnityEngine.Object BPHHALPPCME)
	{
		if (FGFCMBNBBBP == null)
		{
			FGFCMBNBBBP = new Dictionary<string, List<UnityEngine.Object>>();
		}
		if (!FGFCMBNBBBP.ContainsKey(APEDFLNAADO))
		{
			FGFCMBNBBBP.Add(APEDFLNAADO, new List<UnityEngine.Object>());
		}
		if (!FGFCMBNBBBP.get_Item(APEDFLNAADO).Contains(BPHHALPPCME))
		{
			FGFCMBNBBBP.get_Item(APEDFLNAADO).Add(BPHHALPPCME);
		}
	}

	private void OnEnable()
	{
		BKLNOBHICGJ();
	}

	private void GJIEOKEBCDF(bool NMBFAHLNFFF)
	{
		BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GJIEOKEBCDF(NMBFAHLNFFF);
	}

	public void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			MILCBKAAPHG();
		}
	}

	private void KMLFLLABOLM()
	{
		foreach (List<UnityEngine.Object> value in FGFCMBNBBBP.Values)
		{
			foreach (UnityEngine.Object item in value)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		FGFCMBNBBBP.Clear();
	}

	private void HLEMONBIDPI(EMPGCFDEPAD EBFPIMBCJIN)
	{
		if (EBFPIMBCJIN != null)
		{
			EAMGOKHNNAN = new EMPGCFDEPAD[EBFPIMBCJIN.GKOJBHNLDEI.Count];
			for (int i = 0; i < EBFPIMBCJIN.GKOJBHNLDEI.Count; i++)
			{
				uint num = EBFPIMBCJIN.GKOJBHNLDEI[i];
				EAMGOKHNNAN[i] = LKPKEOCIFAI.NEPDOPMNJAI.GetDataById(num);
			}
		}
	}

	private void PCFNECBHMMF(string EEOJANDGDGI)
	{
		GameObject lLJMDMEOLKJ = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ;
		FEBFGMODJPK.NAPEBHPKMDG(PlayableDirector, lLJMDMEOLKJ, EEOJANDGDGI, MOOEAIDOGJM: false, HFFBNOLPGEK.AEHJFOBNOHA(), HFFBNOLPGEK.GKPPPLJANMI());
	}

	private void HMONOPHLILK()
	{
		if (PlayableDirector == null)
		{
			return;
		}
		BarrackTimelineCameraStartPos component = PlayableDirector.GetComponent<BarrackTimelineCameraStartPos>();
		if (!(BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO == BBBNMHJHDJO.Interact.ToString()))
		{
			if (null == component || !component.hasValue)
			{
				BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.Interact);
				BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.LBFNKLGHBHD();
				return;
			}
			Transform transform = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.ICPAOEKANDO(BBBNMHJHDJO.Interact.ToString()).VirtualCamera.gameObject.transform;
			transform.localPosition = component.camLocalPosition;
			transform.localRotation = component.camLocalRotation;
			transform.localScale = component.camLocalScale;
			BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.Interact);
			BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.LBFNKLGHBHD();
		}
	}

	public bool GCKEKIHDCJN()
	{
		if (CurInteractData != null && CurInteractData.INILDFHAHPI)
		{
			return false;
		}
		if (FacilityBarrackModelTimelineState != MLGDLPGIOHC.Playing)
		{
			if (FacilityBarrackModelTimelineState == MLGDLPGIOHC.Waiting && CurInteractData != null)
			{
				return CurInteractData.BLNAOJMECEA < 0.009999999776482582;
			}
			return false;
		}
		return true;
	}

	public void JBBJADLOCNL(bool PNPGCIHOOEP = false)
	{
		PADGGGDJECG(PNPGCIHOOEP, OPAGAOPBBKL: true);
	}

	private void IHDPFEKEFKN(PlayableDirector DGHDEHALJAN)
	{
		if (!(DGHDEHALJAN == null))
		{
			CriAtomVoiceOwner component = DGHDEHALJAN.GetComponent<CriAtomVoiceOwner>();
			if (component != null && component.Owner == AFEMFOIDIEC)
			{
				component.Owner = null;
				component.enabled = false;
			}
		}
	}

	private void BGKNPAPFDKB(bool PNPGCIHOOEP, bool OPAGAOPBBKL)
	{
		bool jEENIGGENFF = JEENIGGENFF;
		int fFPKGLJEKAF = FFPKGLJEKAF;
		if (jEENIGGENFF)
		{
			IFBNKIHCEAC?.Dispose();
			JLKBPLCDDFF?.Dispose();
			if (OPAGAOPBBKL)
			{
				CriWareAudioController.JDJAIPDKAJB(AFEMFOIDIEC);
			}
		}
		if (PNPGCIHOOEP)
		{
			MEAGPHBAJJK?.Invoke(0L);
		}
		if (!jEENIGGENFF || fFPKGLJEKAF == FFPKGLJEKAF)
		{
			MEAGPHBAJJK = null;
			if (null != PlayableDirector && (!PNPGCIHOOEP || JEENIGGENFF))
			{
				OBDBNNJGOEP();
			}
			if (null != AnimPlayableDirector && AnimPlayableDirector.state == PlayState.Playing)
			{
				AnimPlayableDirector.Stop();
			}
			if (!jEENIGGENFF && CriWareAudioController.IMEHFOJFKKB != null && CriWareAudioController.IMEHFOJFKKB.characterSource.GCKEKIHDCJN() && FacilityBarrackModelTimelineState != MLGDLPGIOHC.Stop)
			{
				CriWareAudioController.NIFKNICFMKK();
			}
			FFPKGLJEKAF++;
			IHDPFEKEFKN(AnimPlayableDirector);
			IHDPFEKEFKN(PlayableDirector);
			FacilityBarrackModelTimelineState = MLGDLPGIOHC.Stop;
		}
	}

	public bool IGCOOBEOBAN()
	{
		return FOONEFDNIBD;
	}

	private bool JKODJFHKKPB(EMPGCFDEPAD EBFPIMBCJIN, bool MJILMANNECM = true)
	{
		if (MJILMANNECM && !HBBNJLOIILM(EBFPIMBCJIN))
		{
			CurInteractData = null;
			return false;
		}
		CurInteractData = EBFPIMBCJIN;
		if (!CurInteractData.MBGNCCMEIFC)
		{
			return false;
		}
		if (EBFPIMBCJIN.GHGCCFOPMOP)
		{
			JNBJFAAAFJB();
		}
		else
		{
			CEMHPJGGHMC();
		}
		return true;
	}

	public void AAKMHEKKGKH(bool DOPNDNCHIAB)
	{
		if (!DOPNDNCHIAB)
		{
			if (BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO != BBBNMHJHDJO.Base.ToString())
			{
				BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.Base);
			}
			CAFFMANBOHO();
		}
		else
		{
			if (BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO != BBBNMHJHDJO.LookAt.ToString())
			{
				BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.LookAt);
			}
			FIALBLHFEEM();
		}
	}

	private EMPGCFDEPAD GPDOMCAOMAB(RepeatedField<uint> CJNGNFKPNBF)
	{
		List<EMPGCFDEPAD> list = new List<EMPGCFDEPAD>();
		List<EMPGCFDEPAD> list2 = new List<EMPGCFDEPAD>();
		for (int i = 0; i < CJNGNFKPNBF.Count; i++)
		{
			EMPGCFDEPAD dataById = LKPKEOCIFAI.NEPDOPMNJAI.GetDataById(CJNGNFKPNBF[i]);
			if (HBBNJLOIILM(dataById))
			{
				list.Add(dataById);
			}
		}
		foreach (EMPGCFDEPAD item in list)
		{
			if (IEGJNFJKJBG != null && !IEGJNFJKJBG.Contains(item.DAHPEOMBIBP) && item.HPPOAIFKDBH == 0)
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			foreach (EMPGCFDEPAD item2 in list)
			{
				KPFEBJKGCCA(item2.DAHPEOMBIBP);
			}
			list2 = list;
		}
		int[] array = new int[list2.Count];
		for (int j = 0; j < list2.Count; j++)
		{
			EMPGCFDEPAD eMPGCFDEPAD = list2.get_Item(j);
			array[j] = (int)eMPGCFDEPAD.HKBKMKOIBMD;
		}
		if (array.Length == 0)
		{
			return null;
		}
		int index = KBEBLHEANKM.OCPPCANHMNG(array);
		return list2.get_Item(index);
	}

	private void JNBJFAAAFJB()
	{
		IHIMFILGBKO CS_0024_003C_003E8__locals57 = new IHIMFILGBKO();
		CS_0024_003C_003E8__locals57._003C_003E4__this = this;
		BGKNPAPFDKB(PNPGCIHOOEP: true, OPAGAOPBBKL: false);
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(HFFBNOLPGEK.BOHJCMEPBHO);
		if (dataById == null)
		{
			return;
		}
		string text = (CurInteractData.GHGCCFOPMOP ? dataById.KLDKNABOGDF : dataById.HACANAMJBIG);
		string text2 = string.Format(CurInteractData.GCMLKHLELJG, text);
		string lJOKKHADJFE = text + "/" + text2;
		CurPlayTimelineObj = Singleton<JIHMNDGPNMF>.Instance.JLBDBEKGABD(lJOKKHADJFE, base.transform);
		if (null == CurPlayTimelineObj)
		{
			return;
		}
		CurPlayTimelineObj.name = CurPlayTimelineObj.name.Replace("(Clone)", "");
		PlayableDirector = CurPlayTimelineObj.GetComponent<PlayableDirector>();
		MOBIPNEJKOB(PIKGOEEGEFD);
		CS_0024_003C_003E8__locals57.modelGameObject = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ;
		CS_0024_003C_003E8__locals57.useOwnedVoice = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.OHDAOPDBDEJ;
		CS_0024_003C_003E8__locals57.interactionVersion = NIELKKPBCGE(PlayableDirector, CS_0024_003C_003E8__locals57.modelGameObject, CS_0024_003C_003E8__locals57.useOwnedVoice);
		CS_0024_003C_003E8__locals57.voiceDirector = PlayableDirector;
		JOMOBEMCGHL = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ.GetComponent<ModelBonesGroup>();
		IEACMKBNCLB = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
		CS_0024_003C_003E8__locals57.hasCameraInTimeline = false;
		uint nDJBNOBLPJJ = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ?.MAIHPJHPLOI ?? Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(dataById.IHCHOJFOAAJ, 2u, HFFBNOLPGEK.OMPKIALFHKL);
		BMMDFPOMILL.EAFKFOIONPD(CurPlayTimelineObj, dataById.IHCHOJFOAAJ, nDJBNOBLPJJ);
		foreach (PlayableBinding output in PlayableDirector.playableAsset.outputs)
		{
			if (output.streamName == "Character")
			{
				PlayableDirector.SetGenericBinding(output.sourceObject, CS_0024_003C_003E8__locals57.modelGameObject);
			}
			else if (output.streamName.Contains("Weapon"))
			{
				PlayableDirector.SetGenericBinding(output.sourceObject, JOMOBEMCGHL.Weapon);
			}
			else if (output.streamName.Contains("CM vcam3") || output.streamName.Contains("Camera") || output.streamName.Contains("Camera1"))
			{
				UnityEngine.Object genericBinding = PlayableDirector.GetGenericBinding(output.sourceObject);
				if (genericBinding != null)
				{
					if (genericBinding is GameObject gameObject)
					{
						gameObject.SetActive(value: false);
					}
					if (genericBinding is Animator animator)
					{
						animator.gameObject.SetActive(value: false);
					}
				}
				Transform transform = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.ICPAOEKANDO(BBBNMHJHDJO.Interact.ToString()).VirtualCamera.gameObject.transform;
				transform.parent.localEulerAngles = new Vector3(0f, 180f, 0f);
				PlayableDirector.SetGenericBinding(output.sourceObject, transform.GetComponent<Animator>());
				CS_0024_003C_003E8__locals57.hasCameraInTimeline = true;
			}
			else if (output.streamName.Contains("Load Effect Track") || output.streamName.Contains("PlayerCostumeEffect"))
			{
				PlayableDirector.SetGenericBinding(output.sourceObject, IEACMKBNCLB);
			}
		}
		PCFNECBHMMF(dataById.HACANAMJBIG);
		FacilityBarrackModelTimelineState = MLGDLPGIOHC.Waiting;
		PlayableDirector.gameObject.SetActive(value: false);
		PlayableDirector.Stop();
		HLEECEGHKJD(CurInteractData.EJEAFLAIJLG);
		Action<long> action = (long l) =>
		{
			if (CS_0024_003C_003E8__locals57._003C_003E4__this.EKJLJMFOMOL(CS_0024_003C_003E8__locals57.interactionVersion, CS_0024_003C_003E8__locals57.modelGameObject, CS_0024_003C_003E8__locals57.useOwnedVoice, BHAHNPPADDP: true) && !(CS_0024_003C_003E8__locals57.voiceDirector == null))
			{
				if (!CS_0024_003C_003E8__locals57._003C_003E4__this.FOONEFDNIBD)
				{
					CS_0024_003C_003E8__locals57._003C_003E4__this.MOBIPNEJKOB(CS_0024_003C_003E8__locals57._003C_003E4__this.PIKGOEEGEFD);
				}
				if (CS_0024_003C_003E8__locals57.hasCameraInTimeline && CS_0024_003C_003E8__locals57._003C_003E4__this.FOONEFDNIBD)
				{
					CS_0024_003C_003E8__locals57._003C_003E4__this.HMONOPHLILK();
				}
				CS_0024_003C_003E8__locals57._003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: false);
				CS_0024_003C_003E8__locals57._003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Playing;
				if (!CS_0024_003C_003E8__locals57.useOwnedVoice)
				{
					CriWareAudioController.NIFKNICFMKK();
				}
				if (CS_0024_003C_003E8__locals57._003C_003E4__this.PlayableDirector != null)
				{
					CS_0024_003C_003E8__locals57._003C_003E4__this.PlayableDirector.gameObject.SetActive(value: true);
				}
				CS_0024_003C_003E8__locals57._003C_003E4__this.KINGMMNFNEF(CS_0024_003C_003E8__locals57._003C_003E4__this.PlayableDirector);
				if (CS_0024_003C_003E8__locals57._003C_003E4__this.PlayableDirector != null)
				{
					CS_0024_003C_003E8__locals57._003C_003E4__this.PlayableDirector.Play();
				}
				CS_0024_003C_003E8__locals57._003C_003E4__this.OOLDAHIIJGN(CS_0024_003C_003E8__locals57._003C_003E4__this.CurInteractData);
			}
		};
		if (CurInteractData.BLNAOJMECEA > 0.0)
		{
			IFBNKIHCEAC = Observable.Timer(TimeSpan.FromSeconds(CurInteractData.BLNAOJMECEA)).Subscribe(action);
		}
		else
		{
			action(0L);
		}
		MEAGPHBAJJK = (long l) =>
		{
			if (CS_0024_003C_003E8__locals57._003C_003E4__this.EKJLJMFOMOL(CS_0024_003C_003E8__locals57.interactionVersion, CS_0024_003C_003E8__locals57.modelGameObject, CS_0024_003C_003E8__locals57.useOwnedVoice) && null != CS_0024_003C_003E8__locals57._003C_003E4__this.PlayableDirector)
			{
				CS_0024_003C_003E8__locals57._003C_003E4__this.PHNIDPPOFLD();
				if (!CS_0024_003C_003E8__locals57._003C_003E4__this.BOMJFEOJBMD(CS_0024_003C_003E8__locals57._003C_003E4__this.CurInteractData))
				{
					if (CS_0024_003C_003E8__locals57._003C_003E4__this.FacilityBarrackModelTimelineState == MLGDLPGIOHC.Playing)
					{
						BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(FFNJFLLKPJB.BarrackIdle.ToString());
					}
					CS_0024_003C_003E8__locals57._003C_003E4__this.GHHKFEMNEGL(AIHNDAKLADB: false);
					CS_0024_003C_003E8__locals57._003C_003E4__this.OLFPNOHCKNO(HAGLNLAFGNA: true);
					if (CS_0024_003C_003E8__locals57._003C_003E4__this.FOONEFDNIBD && BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO != BBBNMHJHDJO.LookAt.ToString())
					{
						BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO: true, 0u, DGDBIPPOGCN: false);
					}
				}
				CS_0024_003C_003E8__locals57._003C_003E4__this.OBDBNNJGOEP();
			}
		};
		JLKBPLCDDFF = Observable.Timer(TimeSpan.FromSeconds(PlayableDirector.duration + CurInteractData.BLNAOJMECEA)).Subscribe((long l) =>
		{
			if (CS_0024_003C_003E8__locals57._003C_003E4__this.EKJLJMFOMOL(CS_0024_003C_003E8__locals57.interactionVersion, CS_0024_003C_003E8__locals57.modelGameObject, CS_0024_003C_003E8__locals57.useOwnedVoice))
			{
				CS_0024_003C_003E8__locals57._003C_003E4__this.MEAGPHBAJJK?.Invoke(0L);
				CS_0024_003C_003E8__locals57._003C_003E4__this.MEAGPHBAJJK = null;
				if (!CS_0024_003C_003E8__locals57._003C_003E4__this.BOMJFEOJBMD(CS_0024_003C_003E8__locals57._003C_003E4__this.CurInteractData))
				{
					CS_0024_003C_003E8__locals57._003C_003E4__this.FacilityBarrackModelTimelineState = MLGDLPGIOHC.Stop;
					if (CS_0024_003C_003E8__locals57._003C_003E4__this.FOONEFDNIBD && BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.MBFJIJAIOIO != BBBNMHJHDJO.LookAt.ToString())
					{
						BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO: true, 0u, DGDBIPPOGCN: false);
						BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.CIAEDPEJOJI(FFNJFLLKPJB.BarrackIdle.ToString());
					}
				}
				CS_0024_003C_003E8__locals57._003C_003E4__this.ACHEIIKOHOG(CS_0024_003C_003E8__locals57._003C_003E4__this.CurInteractData);
			}
		});
	}

	public bool NCIMAKJCNEH(bool OBBBHOGCEPM = false)
	{
		if (CurInteractData == null)
		{
			return true;
		}
		bool flag = FacilityBarrackModelTimelineState == MLGDLPGIOHC.Playing && null != PlayableDirector && PlayableDirector.state == PlayState.Playing;
		if (!CurInteractData.KKGCFGNFJLN)
		{
			if ((null != AnimPlayableDirector && AnimPlayableDirector.state == PlayState.Playing) || (null != PlayableDirector && PlayableDirector.state == PlayState.Playing))
			{
				return false;
			}
			if (flag)
			{
				return false;
			}
			int num = 201;
			if (OBBBHOGCEPM && CurInteractData != null && CurInteractData.NLCEOGLCJCH == num)
			{
				return true;
			}
			if (FacilityBarrackModelTimelineState == MLGDLPGIOHC.Waiting)
			{
				return false;
			}
		}
		return true;
	}

	private void PADGGGDJECG(bool PNPGCIHOOEP, bool OPAGAOPBBKL)
	{
		BGKNPAPFDKB(PNPGCIHOOEP, OPAGAOPBBKL);
		MELLBHMPEDF();
		GGDELMMMJLN();
		KMLFLLABOLM();
	}

	private void GHHKFEMNEGL(bool AIHNDAKLADB)
	{
		PIKGOEEGEFD = AIHNDAKLADB;
	}

	private void DDBJKNFBCCM(double LMPKNNDBFFF)
	{
		if (null == AnimPlayableDirector)
		{
			return;
		}
		TimelineAsset timelineAsset = AnimPlayableDirector.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		MarkerTrack markerTrack = timelineAsset.markerTrack;
		if (markerTrack == null)
		{
			return;
		}
		foreach (IMarker marker in markerTrack.GetMarkers())
		{
			if (marker is BarrackTimelineResetIdleMaker barrackTimelineResetIdleMaker)
			{
				barrackTimelineResetIdleMaker.time = LMPKNNDBFFF;
			}
		}
	}

	private void ACHEIIKOHOG(EMPGCFDEPAD EBFPIMBCJIN)
	{
		if (BOMJFEOJBMD(EBFPIMBCJIN))
		{
			CurInteractData = JDEHAJLNBMJ(NKMLDIEEAHL.Ahead);
			BPCEFNCMEFE();
		}
	}

	public void CNMIIGPMJFL()
	{
		JINDJLMAKKH();
		JBBJADLOCNL();
		GHHKFEMNEGL(AIHNDAKLADB: false);
		CurInteractData = null;
		if (IEGJNFJKJBG != null)
		{
			IEGJNFJKJBG.Clear();
		}
	}

	public void MELLBHMPEDF()
	{
		IFBNKIHCEAC?.Dispose();
		JLKBPLCDDFF?.Dispose();
		EAMGOKHNNAN = null;
	}

	private void KPFEBJKGCCA(uint NBFPDGJCPEL)
	{
		if (IEGJNFJKJBG != null && IEGJNFJKJBG.Contains(NBFPDGJCPEL))
		{
			IEGJNFJKJBG.Remove(NBFPDGJCPEL);
		}
	}

	private bool BPCEFNCMEFE(EMPGCFDEPAD EBFPIMBCJIN = null)
	{
		if (EAMGOKHNNAN != null && EAMGOKHNNAN.Length != 0 && EBFPIMBCJIN == null)
		{
			return false;
		}
		if (EBFPIMBCJIN == null)
		{
			EBFPIMBCJIN = CurInteractData;
		}
		return JKODJFHKKPB(EBFPIMBCJIN);
	}

	private void HLEECEGHKJD(uint CFOJAGIBLJB)
	{
	}

	private bool EKJLJMFOMOL(int CIKJEHLNBCI, GameObject AGFOOEIJDHF, bool NPHKNLKBDBF, bool BHAHNPPADDP = false)
	{
		if (!NPHKNLKBDBF)
		{
			return true;
		}
		if (CIKJEHLNBCI != FFPKGLJEKAF)
		{
			return false;
		}
		KIBBHKACAFD kIBBHKACAFD = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ;
		return AGFOOEIJDHF != null && AGFOOEIJDHF.activeInHierarchy && kIBBHKACAFD != null && kIBBHKACAFD.LLJMDMEOLKJ == AGFOOEIJDHF && kIBBHKACAFD.OHDAOPDBDEJ;
	}

	private void OnDisable()
	{
		if (JEENIGGENFF)
		{
			JBBJADLOCNL();
		}
		MODICEEOPPK();
		if (TestReset)
		{
			MHJKFADNOAL();
		}
	}

	private void MILCBKAAPHG()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(31001u, EFNGBHDIAMK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(31002u, PKECJAGGODP);
	}

	[CompilerGenerated]
	private void JNHGILGIJLF(float PPOHPBNCOJC)
	{
		IGPLKOAMICI();
	}

	private void EFNGBHDIAMK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!NCIMAKJCNEH(OBBBHOGCEPM: true))
		{
			return;
		}
		HCDHDIEDHGC hCDHDIEDHGC = (HCDHDIEDHGC)DKMPBDOFJNA.PGLIFEADPLM;
		EMPGCFDEPAD eMPGCFDEPAD = JDEHAJLNBMJ(hCDHDIEDHGC.EOJOPBFNMGA);
		if (eMPGCFDEPAD == null)
		{
			return;
		}
		MELLBHMPEDF();
		BGKNPAPFDKB(PNPGCIHOOEP: false, OPAGAOPBBKL: false);
		if (eMPGCFDEPAD.HPPOAIFKDBH != 0 && (eMPGCFDEPAD.HPPOAIFKDBH == 0 || CurInteractData == null || CurInteractData.DAHPEOMBIBP != eMPGCFDEPAD.HPPOAIFKDBH))
		{
			return;
		}
		CurInteractData = eMPGCFDEPAD;
		BPCEFNCMEFE();
		uint gHOANJEJADK = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.GHOANJEJADK;
		if (HFFBNOLPGEK != null)
		{
			if (CurInteractData != null)
			{
				PCKECABHCAJ cDNBFBNDOAL = CGCNFNHJMHK(hCDHDIEDHGC.EOJOPBFNMGA);
				MEOBMIFPMBH.EHHDIGMOFAA(gHOANJEJADK, HFFBNOLPGEK.JJDBINEHHEK, (uint)cDNBFBNDOAL, CurInteractData.IHCHOJFOAAJ, HFFBNOLPGEK.BOHJCMEPBHO);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OnGunTouchLog, null, MEOBMIFPMBH);
			}
		}
		else
		{
			LoggerHelper.Error("尝试与未解锁的人形互动???");
		}
	}

	public void FIALBLHFEEM()
	{
		BarrackCharacterTouchController source = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PAMFMLPHAKK;
		MOCPJCIGMDM = source.ObserveEveryValueChanged((BarrackCharacterTouchController controller) => controller.OMFEHFCOJCD).Subscribe((float PPOHPBNCOJC) =>
		{
			IGPLKOAMICI();
		});
		BAMGENMLPCF = source.ObserveEveryValueChanged((BarrackCharacterTouchController controller) => controller.DGOFOFLAFAM).Subscribe((float PPOHPBNCOJC) =>
		{
			IGPLKOAMICI();
		});
		HMNEDKMPOPO = source.ObserveEveryValueChanged((BarrackCharacterTouchController controller) => controller.AFENMFDENPK).Subscribe((float PPOHPBNCOJC) =>
		{
			IGPLKOAMICI();
		});
	}

	private void PHNIDPPOFLD()
	{
		if (POKOHKJLOPH && null != CGLFAMJNGED)
		{
			CGLFAMJNGED.OBNJKCHELJC(LKPKEOCIFAI.HJEOEEHIBHG.ABICDHONLBA);
			CGLFAMJNGED.IDOJMDGPIGG(LKPKEOCIFAI.HJEOEEHIBHG.EFKEOIGHDKK);
		}
		POKOHKJLOPH = false;
	}

	private void MOBIPNEJKOB(bool AIHNDAKLADB)
	{
		if (null == PlayableDirector || CurInteractData == null || !CurInteractData.GHGCCFOPMOP)
		{
			return;
		}
		foreach (PlayableBinding output in PlayableDirector.playableAsset.outputs)
		{
			if (output.streamName.Contains("CM vcam3") || output.streamName.Contains("Camera") || output.streamName.Contains("Camera1"))
			{
				TrackAsset trackAsset = output.sourceObject as TrackAsset;
				if (trackAsset != null)
				{
					trackAsset.muted = AIHNDAKLADB;
				}
				break;
			}
		}
	}

	private void CGHNFICKFND()
	{
		foreach (TrackAsset outputTrack in ((TimelineAsset)AnimPlayableDirector.playableAsset).GetOutputTracks())
		{
			foreach (IMarker marker in outputTrack.GetMarkers())
			{
				if (marker is BarrackFrameMessageMaker && marker is BarrackTimelineResetIdleMaker oEALJDGBEHO)
				{
					OEALJDGBEHO = oEALJDGBEHO;
					return;
				}
			}
		}
	}

	private void MHJKFADNOAL()
	{
		foreach (PlayableBinding output in AnimPlayableDirector.playableAsset.outputs)
		{
			if (null == output.sourceObject || output.sourceObject.GetType() != typeof(AnimationTrack))
			{
				continue;
			}
			foreach (TimelineClip clip in ((AnimationTrack)output.sourceObject).GetClips())
			{
				if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
				{
					animationPlayableAsset.clip = null;
				}
			}
		}
	}

	private EMPGCFDEPAD JDEHAJLNBMJ(NKMLDIEEAHL CBDBBACLPIP)
	{
		HFFBNOLPGEK = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL;
		uint num = HFFBNOLPGEK.OMPKIALFHKL;
		int num2 = (int)CBDBBACLPIP;
		int num3 = 2010;
		int num4 = 1500;
		long num5;
		if (num2 < num3 && num2 > num4)
		{
			num5 = num * 10000 + num2;
		}
		else
		{
			num2 /= 10;
			num5 = num * 1000 + num2;
		}
		if ((CurInteractData != null && CurInteractData.GKOJBHNLDEI.Count > 0) || CBDBBACLPIP == NKMLDIEEAHL.Ahead)
		{
			HLEMONBIDPI(CurInteractData);
		}
		else
		{
			EAMGOKHNNAN = null;
		}
		if (EAMGOKHNNAN != null && EAMGOKHNNAN.Length != 0)
		{
			List<uint> list = new List<uint>();
			EMPGCFDEPAD[] eAMGOKHNNAN = EAMGOKHNNAN;
			foreach (EMPGCFDEPAD eMPGCFDEPAD in eAMGOKHNNAN)
			{
				if (eMPGCFDEPAD.IHCHOJFOAAJ == num5)
				{
					list.Add(eMPGCFDEPAD.DAHPEOMBIBP);
				}
			}
			if (list.Count <= 0)
			{
				return null;
			}
			EMPGCFDEPAD eMPGCFDEPAD2 = GPDOMCAOMAB(list);
			if (eMPGCFDEPAD2 != null)
			{
				EAMGOKHNNAN = null;
				return eMPGCFDEPAD2;
			}
		}
		JBFOKLHDGGE dataById = LKPKEOCIFAI.NFFAMPBNBKK.GetDataById(num5, ignoreEmpty: true);
		if (dataById == null)
		{
			return null;
		}
		string mCIGEDGMPKK = string.Empty;
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(HFFBNOLPGEK.BOHJCMEPBHO);
		if (dataById2 != null)
		{
			mCIGEDGMPKK = $"c_{dataById2.HACANAMJBIG}_BarrackIdle";
		}
		JNMLHOMLNEE = Singleton<JIHMNDGPNMF>.Instance.PHPLBPIHNEF(dataById2.HACANAMJBIG, mCIGEDGMPKK);
		GFHMHCDDGCA(JNMLHOMLNEE);
		if (dataById != null)
		{
			if (dataById.CIGCKFPGGLN.Count == 1)
			{
				return LKPKEOCIFAI.NEPDOPMNJAI.GetDataById(dataById.CIGCKFPGGLN[0]);
			}
			return GPDOMCAOMAB(dataById.CIGCKFPGGLN);
		}
		return null;
	}

	public void FIIGFMKMLMK(BBBNMHJHDJO PPHILEEABNJ, bool HPMKKJHLDFO = true)
	{
		BarrackCharacterCameraCtrl barrackCharacterCameraCtrl = BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF;
		if (barrackCharacterCameraCtrl == null)
		{
			LoggerHelper.Error("没有找到cameraCtrl");
			return;
		}
		switch (PPHILEEABNJ)
		{
		case BBBNMHJHDJO.Base:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.Base, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.Shot:
		{
			BarrackHelper.JNODPEICECO.BCFEMHBMJDO(FFNJFLLKPJB.battleIdle);
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.Shot, HPMKKJHLDFO);
			KIBBHKACAFD kIBBHKACAFD = BarrackHelper.JNODPEICECO.HAFOJLFGHPJ;
			if (kIBBHKACAFD == null || HNPDKPBBNJF.HKAJBNMPFNJ(kIBBHKACAFD) || HNPDKPBBNJF.HKAJBNMPFNJ(kIBBHKACAFD.PPJGFEAOAKE))
			{
				LoggerHelper.Error("当前模型为空!");
				break;
			}
			Transform transform = null;
			ModelBonesGroup modelBonesGroup = kIBBHKACAFD.LLJMDMEOLKJ.GetComponent(typeof(ModelBonesGroup)) as ModelBonesGroup;
			if (modelBonesGroup != null)
			{
				transform = modelBonesGroup.Head;
			}
			if (transform == null)
			{
				transform = kIBBHKACAFD.PPJGFEAOAKE.Find("Bip001/Bip001 Pelvis/Bip001 Spine/Bip001 Spine1/Bip001 Spine2/Bip001 Neck/Bip001 Head");
			}
			barrackCharacterCameraCtrl.MJAMBMGAOEK(transform);
			barrackCharacterCameraCtrl.MMHCBBMPCON(transform);
			break;
		}
		case BBBNMHJHDJO.Weapon:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.Weapon, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.WeaponToucher:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.WeaponToucher, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.StageUp:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.StageUp, HPMKKJHLDFO);
			break;
		case BBBNMHJHDJO.LookAt:
			barrackCharacterCameraCtrl.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO);
			break;
		}
	}

	[CompilerGenerated]
	private void AMJDDMOLCFB(float PPOHPBNCOJC)
	{
		IGPLKOAMICI();
	}

	public void CPIKNGNMFGK(PointerEventData IKDKPBFGCLO)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	private void JINDJLMAKKH()
	{
		if (FOONEFDNIBD)
		{
			return;
		}
		if (DGLHFOMBFJI != null)
		{
			foreach (AnimationClip item in DGLHFOMBFJI)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item);
			}
		}
		DGLHFOMBFJI = null;
	}

	public void JGILMGLBKIK(bool HBEMDBMDAOB)
	{
		FOONEFDNIBD = HBEMDBMDAOB;
		Singleton<MessageSystemEx>.Instance.SendMessage(31501u, HBEMDBMDAOB);
		if (!FOONEFDNIBD)
		{
			if (CurInteractData != null && CurInteractData.GHGCCFOPMOP)
			{
				if (FacilityBarrackModelTimelineState != MLGDLPGIOHC.Stop)
				{
					GHHKFEMNEGL(AIHNDAKLADB: true);
					MOBIPNEJKOB(PIKGOEEGEFD);
				}
				BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.PKMCADKMLAF(BBBNMHJHDJO.LookAt, HPMKKJHLDFO: false, 0u, DGDBIPPOGCN: false);
			}
			if (FacilityBarrackModelTimelineState == MLGDLPGIOHC.Waiting)
			{
				MELLBHMPEDF();
				FacilityBarrackModelTimelineState = MLGDLPGIOHC.Stop;
			}
		}
		else if (FacilityBarrackModelTimelineState != MLGDLPGIOHC.Stop)
		{
			GHHKFEMNEGL(AIHNDAKLADB: false);
			MOBIPNEJKOB(PIKGOEEGEFD);
		}
	}
}
