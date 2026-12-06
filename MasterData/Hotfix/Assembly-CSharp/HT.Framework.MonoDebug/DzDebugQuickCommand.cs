using UnityEngine;

namespace HT.Framework.MonoDebug;

public class DzDebugQuickCommand : DzMonoDebugBase<DzDebugQuickCommand>
{
	private void LateUpdate()
	{
		if (GJGPDDAFGEK.JKLDDACAEPH() && !(DzMonoDebugBase<DzDebugQuickCommand>.NEHNHKGKEHF != this) && Input.GetKey(KeyCode.LeftAlt))
		{
			if (Input.GetKeyDown(KeyCode.Alpha1))
			{
				DHEKHMOGINN();
			}
			else if (Input.GetKeyDown(KeyCode.Alpha4))
			{
				JGFCKHPGECF();
			}
		}
	}

	private void BDKOKNLAONJ()
	{
		string eFAOABPGIJN = "1#AddBuff@3,1022@99";
		DzMonoDebugBase<DzDebugQuickCommand>.IMEHFOJFKKB.OAFCDALCGPN(eFAOABPGIJN);
	}

	private void OHGMFBOFMMH()
	{
		string eFAOABPGIJN = "1#AddBuff@3,1022@1";
		DzMonoDebugBase<DzDebugQuickCommand>.IMEHFOJFKKB.OAFCDALCGPN(eFAOABPGIJN);
	}

	public override string NFOHNMBCPAM()
	{
		return "暗区快速指令集";
	}

	private void DKPPGDDFACH()
	{
		OAFCDALCGPN("1#GMSetProperty@1113@20");
	}

	private void Start()
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.DarkZoneGoldRun))
		{
			DHEKHMOGINN();
		}
	}

	private void JGFCKHPGECF()
	{
		OAFCDALCGPN("1#Win@0");
	}

	private void DHEKHMOGINN()
	{
		OAFCDALCGPN("1#AddBuff@1013@1");
		OAFCDALCGPN("1#AddBuff@3,10033@0");
	}
}
