using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GF.DarKov.AVG;

public sealed class DarKovAVGInGameNarrationView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class HFMOEDEDBMP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarKovAVGInGameNarrationView _003C_003E4__this;

		public string text;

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
		public HFMOEDEDBMP(int _003C_003E1__state)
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
			DarKovAVGInGameNarrationView darKovAVGInGameNarrationView = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				if (!darKovAVGInGameNarrationView.FEKGKFDGHOF && darKovAVGInGameNarrationView.OJJGINDBBGO.gameObject.activeInHierarchy)
				{
					darKovAVGInGameNarrationView.IEDJLDBJLMP = Mathf.Max(0f, darKovAVGInGameNarrationView.IEDJLDBJLMP - Time.unscaledDeltaTime);
				}
				break;
			}
			if (darKovAVGInGameNarrationView.IEDJLDBJLMP > 0f || darKovAVGInGameNarrationView.FEKGKFDGHOF || !darKovAVGInGameNarrationView.OJJGINDBBGO.gameObject.activeInHierarchy)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			darKovAVGInGameNarrationView.HCOAJHDFMII = null;
			darKovAVGInGameNarrationView.NNMJLEPMOLB = false;
			darKovAVGInGameNarrationView.EICDJKHMOBK = true;
			darKovAVGInGameNarrationView.IMBHHICMJKO = 0f;
			darKovAVGInGameNarrationView.HKALECDKCIC.text = text;
			darKovAVGInGameNarrationView.HKALECDKCIC.maxVisibleCharacters = int.MaxValue;
			darKovAVGInGameNarrationView.HKALECDKCIC.ForceMeshUpdate(ignoreActiveState: true);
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

	private const string HLBNBCBLKFE = "Assets/_UI/ES/Main/ESMainNpcTalkingItem.prefab";

	private const float KAMBKFEHPGH = 10f;

	private const float KOBBHIICDNG = 1f;

	private const float EAKLPJIDJKI = 1920f;

	private const float PEAGPDALPHM = 1080f;

	private ScrollListChild BJJJHABMJFI;

	private Transform OJJGINDBBGO;

	private GameObject EJGDMAAANFG;

	private TMP_Text HKALECDKCIC;

	private AVG3DTextMeshProNovelText ODEHGKBGKGJ;

	private AVG3DUguiTextFadeTMP BJKMAMLOJLO;

	private bool GFOEEOLIKAI;

	private bool DICNKJHBNJG;

	private bool EICDJKHMOBK;

	private float IMBHHICMJKO;

	private Button EGKJHOHLIBN;

	private Animator IOLNINABNNA;

	private Image EFBEPEFLCEC;

	private Sprite PMDGKJGCJDD;

	private Coroutine HCOAJHDFMII;

	private float IEDJLDBJLMP;

	private bool NNMJLEPMOLB;

	private bool PLDLKJOILDG;

	private bool BKPBBBPALHL;

	private GameObject CJPBAMBADCO;

	private bool AKAJOJNLPJF;

	private bool MDHKHJMLLIM;

	private bool FEKGKFDGHOF;

	private bool BIAHCGCMPFM;

	private DarKovAVGDialogueLine LGIMHNGGCBC;

	public Action SkipClicked;

	[CompilerGenerated]
	private int EAKIFHENLIN__BackingField;

	[CompilerGenerated]
	private float DPOJPJBDEJE__BackingField;

	public int FBENCFKBLLJ
	{
		[CompilerGenerated]
		get
		{
			return EAKIFHENLIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EAKIFHENLIN__BackingField = value;
		}
	}

	public float FBIIFMANLHF
	{
		[CompilerGenerated]
		get
		{
			return DPOJPJBDEJE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DPOJPJBDEJE__BackingField = value;
		}
	}

	internal bool GABIINNFGKN => FEKGKFDGHOF;

	private void GIGEBENLFMA()
	{
		if (HCOAJHDFMII != null)
		{
			StopCoroutine(HCOAJHDFMII);
			HCOAJHDFMII = null;
		}
		NNMJLEPMOLB = false;
		IEDJLDBJLMP = 0f;
		EICDJKHMOBK = false;
		IMBHHICMJKO = 0f;
	}

	private void FINCHAMGKOF(TMP_TextInfo KDACCEAFDON)
	{
		FJGAODHNEFO(KDACCEAFDON);
	}

	private void PNNEKGCJJBJ()
	{
		HKALECDKCIC = MKADAHGKDAH<TMP_Text>(OJJGINDBBGO, "Text_Details");
		if (HKALECDKCIC == null)
		{
			throw new InvalidOperationException("局内旁白缺少 Text_Details");
		}
		ODEHGKBGKGJ = HKALECDKCIC.GetComponent<AVG3DTextMeshProNovelText>();
		BJKMAMLOJLO = HKALECDKCIC.GetComponent<AVG3DUguiTextFadeTMP>();
		if (ODEHGKBGKGJ == null || BJKMAMLOJLO == null)
		{
			throw new InvalidOperationException("局内旁白 Text_Details 缺少 AVG3D 打字机组件");
		}
		GFOEEOLIKAI = ODEHGKBGKGJ.enabled;
		DICNKJHBNJG = BJKMAMLOJLO.enabled;
		ODEHGKBGKGJ.enabled = false;
		BJKMAMLOJLO.HBBBCLOIDPP();
		BJKMAMLOJLO.enabled = false;
		HKALECDKCIC = BJKMAMLOJLO.EJLIJMILALO;
		HKALECDKCIC.OnPreRenderText += FINCHAMGKOF;
		EGKJHOHLIBN = MKADAHGKDAH<Button>(OJJGINDBBGO, "Btn_Skip");
		if (EGKJHOHLIBN == null)
		{
			throw new InvalidOperationException("局内旁白缺少 Btn_Skip");
		}
		EGKJHOHLIBN.onClick.AddListener(PBIKIAHCHJG);
		IOLNINABNNA = OJJGINDBBGO.GetComponent<Animator>();
		EFBEPEFLCEC = MKADAHGKDAH<Image>(OJJGINDBBGO, "Img_Avatar");
		if (EFBEPEFLCEC == null)
		{
			throw new InvalidOperationException("局内旁白缺少 Img_Avatar");
		}
		PMDGKJGCJDD = EFBEPEFLCEC.sprite;
		CJPBAMBADCO = null;
	}

	public bool AEADIBBHODK()
	{
		if (!OJACHNFHIDJ())
		{
			return false;
		}
		if (NNMJLEPMOLB)
		{
			HKALECDKCIC.text = LGIMHNGGCBC?.text ?? string.Empty;
		}
		GIGEBENLFMA();
		HKALECDKCIC.maxVisibleCharacters = int.MaxValue;
		HKALECDKCIC.ForceMeshUpdate(ignoreActiveState: true);
		return true;
	}

	public void BNMIMODLHDJ()
	{
		if (FEKGKFDGHOF && FBENCFKBLLJ > 0)
		{
			CriWareAudioController.IPMKBOFCFAK(PLMIMIKOJCG: false, CJPBAMBADCO);
		}
		FEKGKFDGHOF = false;
		BIAHCGCMPFM = false;
		MDHKHJMLLIM = false;
		LGIMHNGGCBC = null;
		IHMAAALOHKC();
		GIGEBENLFMA();
		NIFKNICFMKK();
		if (OJJGINDBBGO != null)
		{
			OJJGINDBBGO.gameObject.SetActive(value: false);
			ANIMGFNGEAE();
		}
		PLDLKJOILDG = false;
		FBIIFMANLHF = 0f;
	}

	public bool OJACHNFHIDJ()
	{
		if (!NNMJLEPMOLB)
		{
			return EICDJKHMOBK;
		}
		return true;
	}

	private bool DLNJGFLCGFJ()
	{
		if (HKALECDKCIC == null || !HKALECDKCIC.isActiveAndEnabled || HKALECDKCIC.canvasRenderer.GetInheritedAlpha() < 0.999f)
		{
			return false;
		}
		if (IOLNINABNNA != null && IOLNINABNNA.isActiveAndEnabled && IOLNINABNNA.runtimeAnimatorController != null)
		{
			AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(0);
			if (IOLNINABNNA.IsInTransition(0) || (currentAnimatorStateInfo.IsName("FadeIn") && currentAnimatorStateInfo.normalizedTime < 1f))
			{
				return false;
			}
		}
		if (!AKAJOJNLPJF && DMAIBPDOCDD.FGBACJJCFIB != null)
		{
			PMGFNCDEIDC pMGFNCDEIDC = DMAIBPDOCDD.FGBACJJCFIB.LOHECKBOHHM();
			if (!DMAIBPDOCDD.FGBACJJCFIB.FLIEAFHCOJM || (pMGFNCDEIDC != null && pMGFNCDEIDC.MLOFJMFNPON == EMGHOEPCKLH.FadeIn))
			{
				return false;
			}
		}
		return true;
	}

	public bool AEBKIKIFKMO(int JLJHBKBMGJD, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		NIFKNICFMKK();
		if (JLJHBKBMGJD <= 0)
		{
			return true;
		}
		if (CriWareAudioController.IMEHFOJFKKB == null)
		{
			PGJKIKKCAPJ = $"语音播放失败：CRI 音频系统未初始化 voiceId={JLJHBKBMGJD}";
			return false;
		}
		if (LKPKEOCIFAI.KFHLCPMNANK == null)
		{
			PGJKIKKCAPJ = $"语音播放失败：Audio 表未初始化 voiceId={JLJHBKBMGJD}";
			return false;
		}
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(JLJHBKBMGJD, ignoreEmpty: true);
		if (dataById == null || !CGBMGEDJEOK.APBHHJMBOJF(dataById.DNJKIJKGJMI, out var MBLPFGDKBDM) || MBLPFGDKBDM != PIHHLFFNOCK.Voice)
		{
			PGJKIKKCAPJ = $"语音播放失败：Audio 表不存在该 Voice 类型配置 voiceId={JLJHBKBMGJD}";
			return false;
		}
		try
		{
			CGBMGEDJEOK.NKKGDLBIJJL(JLJHBKBMGJD, CJPBAMBADCO);
			FBENCFKBLLJ = JLJHBKBMGJD;
			return true;
		}
		catch (Exception arg)
		{
			NIFKNICFMKK();
			PGJKIKKCAPJ = $"语音播放异常 voiceId={JLJHBKBMGJD}\n{arg}";
			return false;
		}
	}

	private void Update()
	{
		if (BIAHCGCMPFM)
		{
			if (DLNJGFLCGFJ())
			{
				BIAHCGCMPFM = false;
				FEKGKFDGHOF = false;
				KGNGPHEBNAD();
				if (FBENCFKBLLJ > 0)
				{
					CriWareAudioController.IPMKBOFCFAK(PLMIMIKOJCG: false, CJPBAMBADCO);
				}
			}
		}
		else if (EICDJKHMOBK && !FEKGKFDGHOF && !(HKALECDKCIC == null) && HKALECDKCIC.isActiveAndEnabled)
		{
			IMBHHICMJKO += Time.deltaTime;
			bool flag = FJGAODHNEFO(HKALECDKCIC.textInfo);
			HKALECDKCIC.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
			if (flag)
			{
				EICDJKHMOBK = false;
			}
		}
	}

	public void NIFKNICFMKK()
	{
		if (FBENCFKBLLJ > 0)
		{
			if (FEKGKFDGHOF)
			{
				CriWareAudioController.IPMKBOFCFAK(PLMIMIKOJCG: false, CJPBAMBADCO);
			}
			CriWareAudioController.NIFKNICFMKK(CJPBAMBADCO);
		}
		FBENCFKBLLJ = 0;
	}

	public void FJCKNDEFDKB(DarKovAVGDialogueLine ODKPJDPIGOE)
	{
		FEKGKFDGHOF = false;
		BIAHCGCMPFM = false;
		LGIMHNGGCBC = ODKPJDPIGOE;
		MDHKHJMLLIM = true;
		BMHFLKLEDED();
		GIGEBENLFMA();
		ANIMGFNGEAE();
		FBIIFMANLHF = (PLDLKJOILDG ? 0f : 1f);
		PLDLKJOILDG = true;
		OJJGINDBBGO.gameObject.SetActive(value: true);
		KGNGPHEBNAD();
		if (FBIIFMANLHF > 0f && IOLNINABNNA != null)
		{
			IOLNINABNNA.Rebind();
			IOLNINABNNA.Update(0f);
		}
		NNMJLEPMOLB = true;
		IEDJLDBJLMP = FBIIFMANLHF;
		HCOAJHDFMII = StartCoroutine(ENIJNMFBBIC(ODKPJDPIGOE?.text ?? string.Empty));
	}

	public void PBPFEAHOJDM()
	{
		if (MDHKHJMLLIM && (!FEKGKFDGHOF || BIAHCGCMPFM))
		{
			BIAHCGCMPFM = false;
			FEKGKFDGHOF = true;
			if (FBENCFKBLLJ > 0)
			{
				CriWareAudioController.IPMKBOFCFAK(PLMIMIKOJCG: true, CJPBAMBADCO);
			}
			IHMAAALOHKC();
			if (OJJGINDBBGO != null)
			{
				OJJGINDBBGO.gameObject.SetActive(value: false);
			}
		}
	}

	[IteratorStateMachine(typeof(HFMOEDEDBMP))]
	private IEnumerator ENIJNMFBBIC(string EFAOABPGIJN)
	{
		//yield-return decompiler failed: Could not find currentField
		return new HFMOEDEDBMP(0)
		{
			_003C_003E4__this = this,
			text = EFAOABPGIJN
		};
	}

	private static T MKADAHGKDAH<T>(Transform IIHMKDNGOAA, string BKMKLPILHGN) where T : Component
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		T[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<T>(includeInactive: true);
		foreach (T val in componentsInChildren)
		{
			if (val != null && val.name == BKMKLPILHGN)
			{
				return val;
			}
		}
		return null;
	}

	private void KGNGPHEBNAD()
	{
		if (!BKPBBBPALHL && !LBKIEKEGODH.KAKGOBDGHCI() && !(EGKJHOHLIBN == null) && DMAIBPDOCDD.FGBACJJCFIB != null)
		{
			DMAIBPDOCDD.FGBACJJCFIB.CPABNECANMF(KeyCode.Return, EGKJHOHLIBN, JAHJKNABLFO: true);
			BKPBBBPALHL = true;
		}
	}

	public DarKovAVGInGameNarrationView()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void EPHBLBLFANB()
	{
		if (AKAJOJNLPJF)
		{
			return;
		}
		ScrollListChild scrollListChild = EOHGDGHPAMA.IHAKNJBNBLI();
		if (scrollListChild == null || scrollListChild == BJJJHABMJFI)
		{
			return;
		}
		Transform transform = scrollListChild.JBJILGPFMHJ();
		if (!(transform == null))
		{
			bool mDHKHJMLLIM = MDHKHJMLLIM;
			DarKovAVGDialogueLine lGIMHNGGCBC = LGIMHNGGCBC;
			Sprite sprite = ((EFBEPEFLCEC != null) ? EFBEPEFLCEC.sprite : null);
			int maxVisibleCharacters = ((HKALECDKCIC != null) ? HKALECDKCIC.maxVisibleCharacters : int.MaxValue);
			IHMAAALOHKC();
			GIGEBENLFMA();
			DLGIIJMLEJI();
			if (EGKJHOHLIBN != null)
			{
				EGKJHOHLIBN.onClick.RemoveListener(PBIKIAHCHJG);
			}
			if (BJJJHABMJFI != null && OJJGINDBBGO != null)
			{
				BJJJHABMJFI.HPHCNHJIOMP(OJJGINDBBGO);
			}
			BJJJHABMJFI = scrollListChild;
			OJJGINDBBGO = transform;
			PNNEKGCJJBJ();
			if (sprite != null)
			{
				EFBEPEFLCEC.sprite = sprite;
			}
			if (!mDHKHJMLLIM || lGIMHNGGCBC == null || FEKGKFDGHOF)
			{
				OJJGINDBBGO.gameObject.SetActive(value: false);
				return;
			}
			OJJGINDBBGO.gameObject.SetActive(value: true);
			KGNGPHEBNAD();
			HKALECDKCIC.text = lGIMHNGGCBC.text ?? string.Empty;
			HKALECDKCIC.maxVisibleCharacters = maxVisibleCharacters;
			HKALECDKCIC.ForceMeshUpdate(ignoreActiveState: true);
		}
	}

	public void FKBEHNIDJED()
	{
		EOHGDGHPAMA.KBELCNEMDOF -= EPHBLBLFANB;
		BNMIMODLHDJ();
		DDNAFOLLLAL();
		if (EGKJHOHLIBN != null)
		{
			EGKJHOHLIBN.onClick.RemoveListener(PBIKIAHCHJG);
		}
		DLGIIJMLEJI();
		if (BJJJHABMJFI != null && OJJGINDBBGO != null)
		{
			BJJJHABMJFI.HPHCNHJIOMP(OJJGINDBBGO);
		}
		else if (OJJGINDBBGO != null)
		{
			UnityEngine.Object.Destroy(OJJGINDBBGO.gameObject);
		}
		if (EJGDMAAANFG != null)
		{
			UnityEngine.Object.Destroy(EJGDMAAANFG);
		}
		OJJGINDBBGO = null;
		BJJJHABMJFI = null;
		EFBEPEFLCEC = null;
		PMDGKJGCJDD = null;
		UnityEngine.Object.Destroy(gameObject);
	}

	private void DLGIIJMLEJI()
	{
		if (HKALECDKCIC != null)
		{
			HKALECDKCIC.OnPreRenderText -= FINCHAMGKOF;
		}
		if (ODEHGKBGKGJ != null)
		{
			ODEHGKBGKGJ.enabled = GFOEEOLIKAI;
		}
		if (BJKMAMLOJLO != null)
		{
			BJKMAMLOJLO.enabled = DICNKJHBNJG;
		}
		ODEHGKBGKGJ = null;
		BJKMAMLOJLO = null;
	}

	public void EKELMLFAEFL()
	{
		if (!FEKGKFDGHOF)
		{
			return;
		}
		if (!MDHKHJMLLIM || LGIMHNGGCBC == null)
		{
			FEKGKFDGHOF = false;
			return;
		}
		BIAHCGCMPFM = true;
		if (OJJGINDBBGO != null)
		{
			OJJGINDBBGO.gameObject.SetActive(value: true);
		}
		if (IOLNINABNNA != null && IOLNINABNNA.isActiveAndEnabled && IOLNINABNNA.runtimeAnimatorController != null)
		{
			IOLNINABNNA.Update(0f);
		}
	}

	private void ANIMGFNGEAE()
	{
		if (!(HKALECDKCIC == null))
		{
			HKALECDKCIC.text = string.Empty;
			HKALECDKCIC.ForceMeshUpdate(ignoreActiveState: true);
		}
	}

	private bool FJGAODHNEFO(TMP_TextInfo KDACCEAFDON)
	{
		bool flag = true;
		for (int i = 0; i < KDACCEAFDON.characterCount; i++)
		{
			TMP_CharacterInfo tMP_CharacterInfo = KDACCEAFDON.characterInfo[i];
			if (tMP_CharacterInfo.isVisible)
			{
				byte b = (EICDJKHMOBK ? ((byte)Mathf.Clamp((IMBHHICMJKO - (float)i / 10f - 0.1f) / 0.2f * 255f, 0f, 255f)) : byte.MaxValue);
				flag &= b == byte.MaxValue;
				Color32[] colors = KDACCEAFDON.meshInfo[tMP_CharacterInfo.materialReferenceIndex].colors32;
				for (int j = 0; j < 4; j++)
				{
					colors[tMP_CharacterInfo.vertexIndex + j].a = b;
				}
			}
		}
		return flag;
	}

	public void KPGDDECJGOJ(Sprite IFECOKPIPNB)
	{
		BMHFLKLEDED();
		EFBEPEFLCEC.sprite = ((IFECOKPIPNB != null) ? IFECOKPIPNB : PMDGKJGCJDD);
	}

	private void PBIKIAHCHJG()
	{
		SkipClicked?.Invoke();
	}

	private void IHMAAALOHKC()
	{
		if (BKPBBBPALHL)
		{
			DMAIBPDOCDD.FGBACJJCFIB?.HBOFFMCBFLO(KeyCode.Return);
			BKPBBBPALHL = false;
		}
	}

	private void LCDPGLOIAGK(bool MFJGCGEDDGD)
	{
		OJJGINDBBGO = EOHGDGHPAMA.KIOMHMGBHLJ(out BJJJHABMJFI);
		if (OJJGINDBBGO == null)
		{
			if (!MFJGCGEDDGD)
			{
				throw new InvalidOperationException("当前主界面没有可用的 NpcTalking 旁白节点");
			}
			DGLKCJOICHH();
		}
		PNNEKGCJJBJ();
	}

	public bool JGFCMPIDEGA()
	{
		if (FBENCFKBLLJ > 0)
		{
			return CriWareAudioController.JGFCMPIDEGA(CJPBAMBADCO);
		}
		return false;
	}

	private void DGLKCJOICHH()
	{
		BJJJHABMJFI = null;
		EJGDMAAANFG = new GameObject("DarKovAVGNarrationPreviewCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
		EJGDMAAANFG.transform.SetParent(transform, worldPositionStays: false);
		Canvas component = EJGDMAAANFG.GetComponent<Canvas>();
		component.renderMode = RenderMode.ScreenSpaceOverlay;
		component.sortingOrder = 30000;
		CanvasScaler component2 = EJGDMAAANFG.GetComponent<CanvasScaler>();
		component2.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		component2.referenceResolution = new Vector2(1920f, 1080f);
		component2.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		component2.matchWidthOrHeight = 1f;
		GameObject gameObject = new GameObject("NpcTalking", typeof(RectTransform));
		gameObject.transform.SetParent(EJGDMAAANFG.transform, worldPositionStays: false);
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.anchorMin = new Vector2(0.5f, 1f);
		rectTransform.anchorMax = new Vector2(0.5f, 1f);
		rectTransform.pivot = new Vector2(0.5f, 1f);
		rectTransform.anchoredPosition = new Vector2(0f, -44f);
		rectTransform.sizeDelta = new Vector2(498f, 110f);
		GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/ES/Main/ESMainNpcTalkingItem.prefab", rectTransform);
		if (gameObject2 == null)
		{
			throw new InvalidOperationException("局内旁白 Prefab 加载失败 path=Assets/_UI/ES/Main/ESMainNpcTalkingItem.prefab");
		}
		OJJGINDBBGO = gameObject2.transform;
		RectTransform rectTransform2 = OJJGINDBBGO as RectTransform;
		if (rectTransform2 != null)
		{
			rectTransform2.anchorMin = Vector2.zero;
			rectTransform2.anchorMax = Vector2.one;
			rectTransform2.offsetMin = Vector2.zero;
			rectTransform2.offsetMax = Vector2.zero;
		}
	}

	public static DarKovAVGInGameNarrationView CPHAJOBJLKL(bool MFJGCGEDDGD)
	{
		GameObject gameObject = new GameObject("DarKovAVGInGameNarrationView");
		try
		{
			DarKovAVGInGameNarrationView darKovAVGInGameNarrationView = gameObject.AddComponent<DarKovAVGInGameNarrationView>();
			darKovAVGInGameNarrationView.AKAJOJNLPJF = MFJGCGEDDGD;
			darKovAVGInGameNarrationView.LCDPGLOIAGK(MFJGCGEDDGD);
			if (!MFJGCGEDDGD)
			{
				EOHGDGHPAMA.KBELCNEMDOF += darKovAVGInGameNarrationView.EPHBLBLFANB;
			}
			darKovAVGInGameNarrationView.BNMIMODLHDJ();
			return darKovAVGInGameNarrationView;
		}
		catch
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
			throw;
		}
	}

	public void DDNAFOLLLAL()
	{
		KPGDDECJGOJ(PMDGKJGCJDD);
	}

	private void BMHFLKLEDED()
	{
		if (OJJGINDBBGO == null)
		{
			throw new InvalidOperationException("局内旁白 Item 尚未初始化");
		}
	}
}
