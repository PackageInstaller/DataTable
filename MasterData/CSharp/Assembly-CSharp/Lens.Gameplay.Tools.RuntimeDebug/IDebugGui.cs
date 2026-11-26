using System;
using UnityEngine;

namespace Lens.Gameplay.Tools.RuntimeDebug;

public interface IDebugGui
{
	void Label(string text, bool bold = false, float width = 0f, Color? textColor = null);

	bool Button(string text, float width = 0f, float height = 0f, TextAnchor alignment = TextAnchor.MiddleCenter, Color? textColor = null, bool enabled = true);

	bool Toggle(bool value, string text, float width = 0f);

	string TextField(string value, float width = 0f);

	string SearchField(string key, string value, float width = 0f);

	T EnumPopup<T>(string key, T value, float width = 0f) where T : struct, Enum;

	bool Foldout(bool expanded, string title);

	void Separator(string title);

	void BeginHorizontal();

	void EndHorizontal();

	void BeginVertical(bool box = false, float width = 0f);

	void EndVertical();

	Vector2 BeginScrollView(Vector2 scroll, float height = 0f);

	void EndScrollView();

	void Space(float pixels);
}
