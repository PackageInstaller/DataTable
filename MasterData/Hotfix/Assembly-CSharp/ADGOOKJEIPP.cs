using CommonFrameWork;
using Google.Protobuf.Collections;
using Lobby.World;
using UnityEngine;
using UnityEngine.Rendering;

public class ADGOOKJEIPP
{
	protected GameObject HLMOFAMOPEF;

	private Transform KNPKFEEOGDJ;

	protected Vector3 CGCDEOAOIAO;

	private Animator JODIKCJCEIP;

	private bool DMCFOOMFJGD = true;

	private Vector3 BGLJGKICHKC;

	public bool JLDANEKNAAH = true;

	public bool OAALJJIPACC;

	private bool JIIHEPLDOPO;

	private bool IACKFLCEIGJ;

	protected void BLKMNHNJHGI(bool JMIBAFKJDJF, bool JOACDLDDPAE = false)
	{
		OAALJJIPACC = JMIBAFKJDJF;
		if ((JODIKCJCEIP == null) | JOACDLDDPAE)
		{
			HLMOFAMOPEF.KJKHOEOBEPE(JMIBAFKJDJF);
			return;
		}
		HLMOFAMOPEF.KJKHOEOBEPE(JLDANEKNAAH: true);
		COBHJKDNJDK(JMIBAFKJDJF);
	}

	public void DJDGABCJKFG(bool JMIBAFKJDJF)
	{
		if (JIIHEPLDOPO && JMIBAFKJDJF != OAALJJIPACC)
		{
			IACKFLCEIGJ = !JMIBAFKJDJF;
			if (JODIKCJCEIP != null)
			{
				COBHJKDNJDK(JMIBAFKJDJF);
			}
			else
			{
				HLMOFAMOPEF.KJKHOEOBEPE(JMIBAFKJDJF);
			}
		}
	}

	private void COBHJKDNJDK(bool JMIBAFKJDJF)
	{
		if (JODIKCJCEIP == null || !JODIKCJCEIP.gameObject.activeInHierarchy)
		{
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = JODIKCJCEIP.GetCurrentAnimatorStateInfo(0);
		if (JMIBAFKJDJF)
		{
			if (!currentAnimatorStateInfo.IsName("FadeIn"))
			{
				PBACAKPNFIM();
				JODIKCJCEIP.SetTrigger("FadeIn");
			}
		}
		else if (!currentAnimatorStateInfo.IsName("FadeOut"))
		{
			PBACAKPNFIM();
			if (currentAnimatorStateInfo.IsName("FadeIn") && currentAnimatorStateInfo.normalizedTime <= 0.2f)
			{
				JODIKCJCEIP.Play("FadeOut", 0, 1f);
			}
			else
			{
				JODIKCJCEIP.SetTrigger("FadeOut");
			}
		}
	}

	public bool HFMANEFAIDP()
	{
		if (HLMOFAMOPEF == null)
		{
			return false;
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera == null)
		{
			return false;
		}
		float num = Vector3.Distance(HLMOFAMOPEF.transform.position, camera.transform.position);
		RepeatedField<double> repeatedField = EOMNJILFLGM();
		return (double)num <= repeatedField[0];
	}

	private bool HIOFCFICLCH(string ADFAFGDMBLM)
	{
		if (JODIKCJCEIP.runtimeAnimatorController == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = JODIKCJCEIP.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger && animatorControllerParameter.name == ADFAFGDMBLM)
			{
				return true;
			}
		}
		return false;
	}

	protected GameObject KPMGEOGIKLJ(string AIAFJJENNMK, Transform KNPKFEEOGDJ, Vector3 CGCDEOAOIAO)
	{
		this.KNPKFEEOGDJ = KNPKFEEOGDJ;
		if (HLMOFAMOPEF == null)
		{
			HLMOFAMOPEF = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(AIAFJJENNMK, MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DFHOKNMLNEA.transform);
			if (HLMOFAMOPEF == null)
			{
				return null;
			}
			HLMOFAMOPEF.GGIKAPJFCNL<SortingGroup>().sortingOrder = 1;
			JODIKCJCEIP = HLMOFAMOPEF.GetComponentInChildren<Animator>();
			if (HLMOFAMOPEF != null && KNPKFEEOGDJ != null)
			{
				HLMOFAMOPEF.transform.position = KNPKFEEOGDJ.position;
				HLMOFAMOPEF.transform.eulerAngles = KNPKFEEOGDJ.transform.eulerAngles + CGCDEOAOIAO;
				BGLJGKICHKC = HLMOFAMOPEF.transform.localScale;
			}
			if (HLMOFAMOPEF != null)
			{
				KBEBLHEANKM.CKHENGIOEJI(HLMOFAMOPEF.transform, KBEBLHEANKM.FPNKAKCJJOI);
			}
		}
		return HLMOFAMOPEF;
	}

	public virtual void Update()
	{
		if (!JLDANEKNAAH)
		{
			BLKMNHNJHGI(JMIBAFKJDJF: false, JOACDLDDPAE: true);
			return;
		}
		EFLDKHCMMLF();
		AEBBDDKDOLP();
	}

	private void EFLDKHCMMLF()
	{
		if (!(HLMOFAMOPEF != null))
		{
			return;
		}
		if (KNPKFEEOGDJ != null)
		{
			HLMOFAMOPEF.transform.position = KNPKFEEOGDJ.position + AGKFMNDFFLG() + HMCBEKENMNA(KNPKFEEOGDJ.position);
			HLMOFAMOPEF.transform.eulerAngles = KNPKFEEOGDJ.transform.eulerAngles + CGCDEOAOIAO;
		}
		if (DMCFOOMFJGD)
		{
			Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
			if (camera != null)
			{
				HLMOFAMOPEF.transform.rotation = Quaternion.LookRotation(camera.transform.forward, camera.transform.up);
			}
		}
	}

	public void HEGKEKAGGDH(bool DEFDKNHGHEM)
	{
		if (!(JODIKCJCEIP == null))
		{
			PBACAKPNFIM();
			if (DEFDKNHGHEM)
			{
				JODIKCJCEIP.SetTrigger("HighLight");
			}
			else
			{
				JODIKCJCEIP.SetTrigger("Normal");
			}
		}
	}

	protected virtual Vector3 HMCBEKENMNA(Vector3 AEIKEGNHHAG)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xA9*/;
	}

	private void AEBBDDKDOLP()
	{
		JIIHEPLDOPO = false;
		if (!JLDANEKNAAH)
		{
			return;
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
		if (camera != null && HLMOFAMOPEF != null)
		{
			float num = 0.1f;
			Vector3 vector = camera.WorldToViewportPoint(HLMOFAMOPEF.transform.position);
			if (!(vector.z > 0f) || !(vector.x > 0f - num) || !(vector.x < 1f + num) || !(vector.y > 0f - num) || !(vector.y < 1f + num))
			{
				BLKMNHNJHGI(JMIBAFKJDJF: false);
				return;
			}
			RepeatedField<double> repeatedField = EOMNJILFLGM();
			float num2 = Vector3.Distance(HLMOFAMOPEF.transform.position, camera.transform.position);
			int num3 = -1;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if ((double)num2 >= repeatedField[i])
				{
					num3 = i;
					break;
				}
			}
			if (num3 == -1)
			{
				BLKMNHNJHGI(JMIBAFKJDJF: false);
				return;
			}
			float num4 = (float)((num3 > 0) ? repeatedField[num3 - 1] : repeatedField[num3]);
			float num5 = (float)repeatedField[num3];
			RepeatedField<double> repeatedField2 = LKPKEOCIFAI.IHMIGPPBMCB.ABDELJFJIJL;
			float a = (float)((num3 > 0) ? repeatedField2[num3 - 1] : repeatedField2[num3]);
			float b = (float)repeatedField2[num3];
			float num6 = Mathf.Lerp(a, b, (num4 - num2) / (num4 - num5));
			HLMOFAMOPEF.transform.localScale = BGLJGKICHKC * num6;
			bool flag = (double)num2 <= repeatedField[0];
			BLKMNHNJHGI(flag);
			if (flag)
			{
				JIIHEPLDOPO = true;
			}
		}
		else
		{
			BLKMNHNJHGI(JMIBAFKJDJF: false);
		}
	}

	protected virtual Vector3 AGKFMNDFFLG()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xA9*/;
	}

	public virtual void BGEOHDGJPOC()
	{
		if (HLMOFAMOPEF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HLMOFAMOPEF);
		}
	}

	private void PBACAKPNFIM()
	{
		if (!(JODIKCJCEIP == null))
		{
			if (HIOFCFICLCH("FadeIn"))
			{
				JODIKCJCEIP.ResetTrigger("FadeIn");
			}
			if (HIOFCFICLCH("FadeOut"))
			{
				JODIKCJCEIP.ResetTrigger("FadeOut");
			}
			if (HIOFCFICLCH("HighLight"))
			{
				JODIKCJCEIP.ResetTrigger("HighLight");
			}
			if (HIOFCFICLCH("Normal"))
			{
				JODIKCJCEIP.ResetTrigger("Normal");
			}
		}
	}

	protected virtual RepeatedField<double> EOMNJILFLGM()
	{
		return LKPKEOCIFAI.IHMIGPPBMCB.ALOCNNOOPCJ;
	}

	protected void PNHNJFFIMLP(GameObject NMMILDIJDLE)
	{
		if (HLMOFAMOPEF != null && NMMILDIJDLE != null)
		{
			HLMOFAMOPEF.transform.SetParent(NMMILDIJDLE.transform);
		}
	}

	public void PHGOAMJKHEP(bool JMIBAFKJDJF)
	{
		JLDANEKNAAH = JMIBAFKJDJF;
		BLKMNHNJHGI(JMIBAFKJDJF, JOACDLDDPAE: true);
	}
}
