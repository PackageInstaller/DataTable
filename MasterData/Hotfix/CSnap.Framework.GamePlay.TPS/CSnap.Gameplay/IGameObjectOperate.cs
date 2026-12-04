namespace CSnap.Gameplay;

public interface IGameObjectOperate
{
	void CreateCheckGameObject(string _resPath);

	void SetPrefabSilence(bool _silence);

	void PlayAnim(string _anim, float progress = 0f);
}
