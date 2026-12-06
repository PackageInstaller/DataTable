using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class VoiceReportPanel
{
	public VoiceItemCtrl HeadCtrl;

	public VoiceItemCtrl DispatchCtrl;

	public VoiceItemCtrl MailCtrl;

	public VoiceItemCtrl HelloCtrl;

	public VoiceItemCtrl Takl1Ctrl;

	public VoiceItemCtrl Takl2Ctrl;

	public AudioSource VoiceAudioSource;

	private GameObject _Obj;

	public VoiceReportPanel(GameObject obj, int cardid, ArmySoldier armySoldier, GameObject VoiceScroll)
	{
		VoiceReportPanel voiceReportPanel = this;
		_Obj = obj;
		AudioSource component = obj.GetComponent<AudioSource>();
		ToggleGroup component2 = obj.GetComponent<ToggleGroup>();
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicCardVoiceConfig.get_Item(cardid + string.Empty);
		Common.ClearChilds(_Obj.transform);
		for (int i = 0; i < list.Count; i++)
		{
			VoiceItemCtrl ctrl = VoiceItemCtrl.Show(obj);
			ctrl.GetComponent<Toggle>().group = component2;
			Dictionary<string, string> voiceDetailBySkinId = CardVoiceManger.GetVoiceDetailBySkinId(i + 1, cardid);
			ctrl.Init(component, cardid, i, voiceDetailBySkinId.get_Item("voice_desc"), voiceDetailBySkinId.get_Item("voice"), list.get_Item(i).get_Item("unlock"), armySoldier, (float hight) =>
			{
				float relativePosition = voiceReportPanel.GetRelativePosition(VoiceScroll.transform, ctrl.transform.position);
				if (relativePosition < -90f)
				{
					obj.transform.DOLocalMoveY(obj.transform.localPosition.y + hight + 30f, 0.5f);
				}
			});
		}
	}

	private float GetRelativePosition(Transform origin, Vector3 position)
	{
		Vector3 lhs = position - origin.position;
		Vector3 zero = Vector3.zero;
		zero.x = Vector3.Dot(lhs, origin.right.normalized);
		zero.y = Vector3.Dot(lhs, origin.up.normalized);
		zero.z = Vector3.Dot(lhs, origin.forward.normalized);
		return zero.y;
	}

	public void ShowObj(bool state)
	{
		_Obj.gameObject.SetActive(state);
	}
}
