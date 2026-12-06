using UnityEngine;
using UnityEngine.UI;

public class ActivityNoticeItemCtrl : HotBehaviour
{
	public RawImage Img;

	public RawImage Name;

	public Transform RedParent;

	protected int _activityId;

	public static ActivityNoticeItemCtrl GetItem(Transform parent, string name, int activityId)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/MainScene/ActivityNoticeItems/" + name + ".prefab", -1, activityId.ToString()).GetHotComponent<ActivityNoticeItemCtrl>();
	}

	public virtual void Show(int activityId)
	{
		_activityId = activityId;
		if (LocalPlayer.inst.model.sex == 1 && activityId == 16)
		{
			WMResourcesHelper.LoadTextureToRawImage(Img, "Textures/MainScene/ui-activity-" + _activityId + "_f.png", (Texture tex) =>
			{
				Img.SetNativeSize();
			});
		}
		else
		{
			WMResourcesHelper.LoadTextureToRawImage(Img, "Textures/MainScene/ui-activity-" + _activityId + ".png", (Texture tex) =>
			{
				Img.SetNativeSize();
			});
		}
		string text = "ui-activity-name-";
		WMClientLanguage.SetLanguageTexture(path: "Textures/MainScene/" + ((_activityId != 42) ? (text + _activityId) : (text + 31)) + ".png", image: Name, callback: (Texture tex) =>
		{
			Name.SetNativeSize();
			if (activityId == 16)
			{
				Name.GetComponent<RectTransform>().localPosition = new Vector2(-117f, -137f);
			}
			else if (activityId == 19)
			{
				RectTransform component = Name.GetComponent<RectTransform>();
				component.localScale = new Vector2(0.7f, 0.7f);
				component.localPosition = new Vector2(-60f, -91f);
			}
		});
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
	}

	public void RefreshRedPoint(bool showRedpoint)
	{
		RedParent.gameObject.SetActive(showRedpoint);
	}

	public int GetActivityId()
	{
		return _activityId;
	}
}
