using UnityEngine;

public class EffectPiaoCtrl : HotBehaviour
{
	private static EffectPiaoCtrl _instance;

	private GameObject _eff;

	public static EffectPiaoCtrl inst
	{
		get
		{
			if (_instance == null)
			{
				_instance = UIRootCtrl.inst.defaultCanvas.gameObject.GetHotComponent<EffectPiaoCtrl>();
			}
			return _instance;
		}
	}

	public void Destroy()
	{
		HotBehaviour.Destroy(_eff);
		_eff = null;
	}

	public void Show()
	{
		if (_eff == null)
		{
			_eff = Common.AddChild(transform, "Effect/UIEffect/piao").gameObject;
		}
		_eff.SetActive(value: true);
	}
}
