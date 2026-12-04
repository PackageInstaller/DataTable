using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class RoleGradeItemView : AUIItemView
{
	[SerializeField]
	private UIList listgrade;

	public void Refresh(int roleGrade)
	{
		listgrade.IdleAll();
		int num = 0;
		RoleGradeTemplateView roleGradeTemplateView = null;
		for (int i = 0; i < 15; i++)
		{
			if (i % 3 == 0)
			{
				roleGradeTemplateView = listgrade.AddListItem().GetComponent<RoleGradeTemplateView>();
			}
			if (roleGradeTemplateView != null)
			{
				int num2 = i % roleGradeTemplateView.ary_img_activation.Length;
				roleGradeTemplateView.ary_img_activation[num2].SetActive(num < roleGrade);
			}
			num++;
		}
		listgrade.SetListReposition(immediately: true);
	}
}
