using UnityEngine;

namespace Lens.Gameplay.Managers;

public interface IMaterialModify : IModify
{
	void SetFloat(int propId, float value, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetInt(int propId, int value, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetVector(int propId, Vector4 value, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetColor(int propId, Color value, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetTexture(int propId, Texture value, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetKeyword(string key, bool enable, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void SetKeywordMask(string key, string mask, bool enable, int maskIndex = -1, int layer = 0, int priority = 0, EConflictStrategy strategy = EConflictStrategy.Coexist);

	void Cancel(int propId, int layer);

	void CancelKeyword(string key, int layer);
}
