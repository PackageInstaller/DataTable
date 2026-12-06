using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DissoveEffectCtrl
{
	private const string effectLizi_red = "Effect/UIEffect/rj_red_lizi.prefab";

	private const string effectLizi_blue = "Effect/UIEffect/rj_blue_lizi.prefab";

	private const string materialPath_red = "Materials_UI/rj_red.mat";

	private const string materialPath_blue = "Materials_UI/rj_blue.mat";

	public static void Play(RawImage role, DissoveType dissoveType, CallbackVoid finished = null)
	{
		Material mat = Object.Instantiate(WMResources.Load<Material>((dissoveType != DissoveType.red) ? "Materials_UI/rj_blue.mat" : "Materials_UI/rj_red.mat"));
		role.material = mat;
		mat.SetFloat("_Progress", 0f);
		Tweener t = role.material.DOFloat(1f, "_Progress", 2.5f).OnComplete(() =>
		{
			finished?.Invoke();
			Object.Destroy(mat);
		});
		t.SetEase(Ease.InOutSine);
		GameObject gameObject = Object.Instantiate(WMResources.Load<GameObject>((dissoveType != DissoveType.red) ? "Effect/UIEffect/rj_blue_lizi.prefab" : "Effect/UIEffect/rj_red_lizi.prefab"));
		Transform transform = gameObject.transform;
		transform.SetParent(role.transform);
		transform.localScale = Vector3.one * 50f;
		((RectTransform)transform).anchoredPosition3D = new Vector3(0f, -270f, 0f);
		Object.Destroy(gameObject, 2.5f);
	}
}
