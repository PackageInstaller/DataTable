using UnityEngine;

public class UnderBGPassSwitcher : MonoBehaviour
{
	public enum NHPEFPFAMBA
	{
		On,
		Off
	}

	[Header("设定所有子节点角色uber材质上的遮挡透视效果开关,运行时生效")]
	public NHPEFPFAMBA m_UnderBGPass = NHPEFPFAMBA.Off;

	private KLFLCLAAAAC IHPGBEIMPGG = KLFLCLAAAAC.eEnemy;

	private StageSide ECPLMNIMDGH = StageSide.Player3;

	private DACCCKOONAM EJNPMGBEMLM;

	private void DMOCJOLDMAK()
	{
		if (EJNPMGBEMLM == null)
		{
			EJNPMGBEMLM = GetComponent<RoleMaterialCtrl>()?.roleMat;
		}
		if (EJNPMGBEMLM == null)
		{
			EJNPMGBEMLM = DACCCKOONAM.NIDCEEDEBIH(gameObject, IHPGBEIMPGG, ECPLMNIMDGH);
		}
		EJNPMGBEMLM?.FELIHKPDNBG(m_UnderBGPass == NHPEFPFAMBA.On);
	}

	private void OnEnable()
	{
		DMOCJOLDMAK();
	}
}
