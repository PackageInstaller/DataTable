using System.Collections.Generic;
using UnityEngine.UI;

public class RoleEditRightSetting : HotBehaviour
{
	public Text textGrids;

	public Text textId;

	public Text textMobility;

	public void Init(int cardId, List<GridVector> gridsPos)
	{
		textGrids.text = gridsPos.Count + "个";
		textId.text = "t_card." + cardId;
		CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(cardId, 0, 1);
		textMobility.text = cardBaseModel.EliteStaticInfo.MoveValue + string.Empty;
	}
}
