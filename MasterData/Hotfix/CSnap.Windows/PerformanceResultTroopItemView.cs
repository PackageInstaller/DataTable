using CSnap.Client;
using UnityEngine;
using cfg.common;

public class PerformanceResultTroopItemView : MonoBehaviour
{
	[SerializeField]
	private TroopMemberCommonView[] aryMember;

	public void Refresh(int[] aryTroopMember)
	{
		int i = 0;
		for (int num = aryMember.Length; i < num; i++)
		{
			int num2 = ((aryTroopMember != null && i < aryTroopMember.Length) ? aryTroopMember[i] : 0);
			TroopMemberCommonView troopMemberCommonView = aryMember[i];
			if (num2 == 0)
			{
				troopMemberCommonView.img_icon.gameObject.SetActive(value: false);
				troopMemberCommonView.img_frame.gameObject.SetActive(value: false);
				continue;
			}
			RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(num2);
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			troopMemberCommonView.img_icon.gameObject.SetActive(value: true);
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, troopMemberCommonView.img_icon);
			troopMemberCommonView.img_frame.gameObject.SetActive(i == 0);
		}
	}
}
