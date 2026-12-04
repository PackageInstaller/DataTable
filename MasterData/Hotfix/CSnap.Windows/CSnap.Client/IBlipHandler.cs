using UnityEngine;

namespace CSnap.Client;

public interface IBlipHandler
{
	bool IsActive { get; set; }

	void UpdateUI(int visibilityFlags, float alpha, Vector2 hudPosition, Vector3 hudRotation);

	void SetVisibilityFlags(int newFlags);

	void UpdateIconsPostion(Vector2 hudPosition, Vector3 hudRotation);

	void SetVisible(bool visible);

	void SetAlpha(float value);

	void SetPosition(Vector2 position);

	void SetRotaion(Vector3 angle);

	void SetScale(float scale);

	void Clear();
}
