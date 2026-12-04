using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class CharacterToneManager
{
	internal static readonly int EyeIndexId = Shader.PropertyToID(GameRender.ShaderKeywords.EyeIndex);

	internal static readonly int MouthIndexId = Shader.PropertyToID(GameRender.ShaderKeywords.MouthIndex);

	internal static readonly int WorldRootCenterId = Shader.PropertyToID(GameRender.ShaderKeywords.WorldRootCenter);

	internal const string EyeIndexPropertyKey = "EyeIndex";

	internal const string MouthIndexPropertyKey = "MouthIndex";

	internal const string eyeBlendShapeName = "eye_1";

	internal const string mouthBlendShapeName = "mouth_1";

	internal const float blendShapeWeight = 100f;

	private readonly List<CharacterToneShading> _emojiCharacters = new List<CharacterToneShading>();

	private readonly List<CharacterToneShading> _planarCharacters = new List<CharacterToneShading>();

	private bool _runtimeDriven;

	private static CharacterToneManager instance;

	public static CharacterToneManager Instance => instance ?? (instance = new CharacterToneManager());

	private CharacterToneManager()
	{
	}

	public void Register(CharacterToneShading character)
	{
		character.RefreshMaterials();
		character.InitializeEmoji();
		character.UpdatePlanarShadows();
		AddCharacter(character);
	}

	public void Unregister(CharacterToneShading character)
	{
		RemoveCharacter(character);
	}

	private void AddCharacter(CharacterToneShading character)
	{
		if (character.ApplyEmoji && !_emojiCharacters.Contains(character))
		{
			_emojiCharacters.Add(character);
		}
		if (!_planarCharacters.Contains(character))
		{
			_planarCharacters.Add(character);
		}
	}

	private void RemoveCharacter(CharacterToneShading character)
	{
		_emojiCharacters.Remove(character);
		_planarCharacters.Remove(character);
	}

	public void SetRuntimeDriven(bool runtimeDriven)
	{
		_runtimeDriven = runtimeDriven;
	}

	public void Update()
	{
		for (int i = 0; i < _emojiCharacters.Count; i++)
		{
			try
			{
				_emojiCharacters.get_Item(i).SetEmoji();
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
			}
		}
		for (int j = 0; j < _planarCharacters.Count; j++)
		{
			_planarCharacters.get_Item(j).UpdatePlanarShadows();
		}
	}
}
