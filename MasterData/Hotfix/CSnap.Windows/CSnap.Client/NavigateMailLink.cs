using System.Collections.Generic;
using CSnap.Core;
using Model;

namespace CSnap.Client;

public class NavigateMailLink : NavigateScreen
{
	public override bool DoCustomNavigate(int param1, int param2)
	{
		ModelMail model = ModelFacade4Lobby.GetModel<ModelMail>();
		List<QuestionnaireData> quesDataList = CollectionPool<List<QuestionnaireData>, QuestionnaireData>.Get();
		model.GetQuesDataList(ref quesDataList);
		ulong num = 0uL;
		for (int i = 0; i < quesDataList.Count; i++)
		{
			if (quesDataList.get_Item(i).carouselId == param1)
			{
				num = quesDataList.get_Item(i).mailId;
				break;
			}
		}
		CollectionPool<List<QuestionnaireData>, QuestionnaireData>.Release(quesDataList);
		if (num != 0)
		{
			model.TryGotoQuesWebByMailId(num);
			return true;
		}
		return false;
	}
}
