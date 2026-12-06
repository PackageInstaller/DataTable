using UnityEngine;
using UnityEngine.UI;

public class BuffIconCtrl : HotBehaviour
{
	public Text Duration;

	public Text Layer;

	public RawImage BG;

	private BaseSkillStatus _status;

	private bool _hide;

	public static BuffIconCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Battle/BattleCardInfo/BuffItem.prefab", -1, string.Empty).GetHotComponent<BuffIconCtrl>();
	}

	public void Init(BaseSkillStatus status)
	{
		_status = status;
		if (status == null || status.RemoveTag)
		{
			Init(string.Empty, 0, isPositive: false, "BuffIcon/zd-fg.png");
			return;
		}
		string iconName = status.GetIconName();
		string picturePath = "BuffIcon/" + iconName + ".png";
		string currentDuration = status.GetCurrentDuration();
		int showLayer = status.GetShowLayer();
		bool isPositive = status.GetIsPositive();
		Init(currentDuration, showLayer, isPositive, picturePath);
	}

	private void Init(string duration, int layer, bool isPositive, string picturePath)
	{
		if (_hide)
		{
			_hide = false;
			gameObject.SetActive(value: true);
		}
		Duration.text = duration;
		ShowLayer(layer);
		WMResourcesHelper.LoadTextureToRawImage(BG, picturePath, (Texture rst) =>
		{
			BG.SetNativeSize();
		});
	}

	public void Refresh()
	{
		Init(_status);
	}

	private void ShowLayer(int layer)
	{
		if (layer > 0)
		{
			Layer.text = layer.ToString();
			Layer.color = Color.white;
		}
		else
		{
			Layer.text = string.Empty;
		}
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
		_hide = true;
	}
}
