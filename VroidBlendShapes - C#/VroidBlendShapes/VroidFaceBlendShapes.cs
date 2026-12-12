using Godot;

namespace VroidBlendShapes;

/// <summary>
/// A list of facial blend shape names used in VRM character models from VRoid Studio.
/// </summary>
public static class VroidFaceBlendShapes
{
    /// <summary>
    /// This blend shape causes the face to be default or poker-faced, normally with both eyes open.
    /// <br/><br/>
    /// This corresponds to the <c>Neutral</c> expression in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName AllNeutral = "Fcl_ALL_Neutral";
    /// <summary>
    /// This blend shape causes the face to be angry or frustrated, normally with both eyes open.
    /// <br/><br/>
    /// This corresponds to the <c>Angry</c> expression in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName AllAngry = "Fcl_ALL_Angry";
    /// <summary>
    /// This blend shape causes the face to be smiling or relieved, normally with both eyes open.
    /// <br/><br/>
    /// This corresponds to the <c>Smiling</c> expression in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName AllSmiling = "Fcl_ALL_Fun";
    /// <summary>
    /// This blend shape causes the face to be joyful or thrilled, normally with both eyes closed.
    /// <br/><br/>
    /// This corresponds to the <c>Happy</c> expression in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName AllHappy = "Fcl_ALL_Joy";
    /// <summary>
    /// This blend shape causes the face to be sad or unhappy, normally with both eyes slightly closed.
    /// <br/><br/>
    /// This corresponds to the <c>Sad</c> expression in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName AllSad = "Fcl_ALL_Sorrow";
    /// <summary>
    /// This blend shape causes the face to be surprised or shocked, normally with both eyes wide open and small.
    /// <br/><br/>
    /// This corresponds to the <c>Surprised</c> expression in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName AllSurprised = "Fcl_ALL_Surprised";

    /// <summary>
    /// This blend shape causes the eyebrows to be angry or lowered.
    /// <br/><br/>
    /// This corresponds to the <c>Eyebrows (Fem/Masc) → Angry</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyebrowsAngry = "Fcl_BRW_Angry";
    /// <summary>
    /// This blend shape causes the eyebrows to be smiling or raised.
    /// <br/><br/>
    /// This corresponds to the <c>Eyebrows (Fem/Masc) → Smiling</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyebrowsSmiling = "Fcl_BRW_Fun";
    /// <summary>
    /// This blend shape causes the eyebrows to be happy or joyful.
    /// <br/><br/>
    /// This corresponds to the <c>Eyebrows (Fem/Masc) → Happy</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyebrowsHappy = "Fcl_BRW_Joy";
    /// <summary>
    /// This blend shape causes the eyebrows to be sad or lowered.
    /// <br/><br/>
    /// This corresponds to the <c>Eyebrows (Fem/Masc) → Sad</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyebrowsSad = "Fcl_BRW_Sorrow";
    /// <summary>
    /// This blend shape causes the eyebrows to be surprised or raised.
    /// <br/><br/>
    /// This corresponds to the <c>Eyebrows (Fem/Masc) → Surprised</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyebrowsSurprised = "Fcl_BRW_Surprised";

    /// <summary>
    /// This blend shape causes the eyes to be default or normal.
    /// <br/><br/>
    /// <b>Note:</b> This blend shape does not seem to have any effect.
    /// </summary>
    public static readonly StringName EyesNatural = "Fcl_EYE_Natural";
    /// <summary>
    /// This blend shape causes the eyes to be angry or narrowed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Angry</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesAngry = "Fcl_EYE_Angry";
    /// <summary>
    /// This blend shape causes the eyes to be closed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes → Closed</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesClosed = "Fcl_EYE_Close";
    /// <summary>
    /// This blend shape causes the right eye to be closed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes → Closed (Right)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesClosedRight = "Fcl_EYE_Close_R";
    /// <summary>
    /// This blend shape causes the left eye to be closed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes → Closed (Left)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesClosedLeft = "Fcl_EYE_Close_L";
    /// <summary>
    /// This blend shape causes the eyes to be smiling or narrowed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Smiling</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesSmiling = "Fcl_EYE_Fun";
    /// <summary>
    /// This blend shape causes the eyes to be joyful or closed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Happy</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesHappy = "Fcl_EYE_Joy";
    /// <summary>
    /// This blend shape causes the right eye to be joyful or closed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Happy (Right)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesHappyRight = "Fcl_EYE_Joy_R";
    /// <summary>
    /// This blend shape causes the left eye to be joyful or closed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Happy (Left)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesHappyLeft = "Fcl_EYE_Joy_L";
    /// <summary>
    /// This blend shape causes the eyes to be sad or narrowed.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Sad</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesSad = "Fcl_EYE_Sorrow";
    /// <summary>
    /// This blend shape causes the eyes to be surprised or wide open and small.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Happy</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesSurprised = "Fcl_EYE_Surprised";
    /// <summary>
    /// This blend shape causes the eyes to be open wide or tall.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes (Fem/Masc) → Open Wide</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesOpenWide = "Fcl_EYE_Spread";
    /// <summary>
    /// This blend shape causes the eye irises to move backwards into the eyes, eventually clipping through.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes → Hide Irises</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesHideIrises = "Fcl_EYE_Iris_Hide";
    /// <summary>
    /// This blend shape causes the eye highlights to move backwards into the eyes, eventually clipping through.
    /// <br/><br/>
    /// This corresponds to the <c>Eyes → Hide Highlights</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName EyesHideHighlights = "Fcl_EYE_Highlight_Hide";

    /// <summary>
    /// This blend shape causes the mouth to be closed.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Closed</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthClosed = "Fcl_MTH_Close";
    /// <summary>
    /// This blend shape causes the mouth to move upwards vertically.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Upwards</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthUpwards = "Fcl_MTH_Up";
    /// <summary>
    /// This blend shape causes the mouth to move downwards vertically.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Downwards</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthDownwards = "Fcl_MTH_Down";
    /// <summary>
    /// This blend shape causes the mouth to be angry or frustrated.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → Angry</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthAngry = "Fcl_MTH_Angry";
    /// <summary>
    /// This blend shape causes the mouth to be narrow or small horizontally.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Narrowness</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthNarrow = "Fcl_MTH_Small";
    /// <summary>
    /// This blend shape causes the mouth to be wide or large horizontally.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Width</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthWide = "Fcl_MTH_Large";
    /// <summary>
    /// This blend shape causes the mouth to be default or poker-faced.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → Neutral</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthNeutral = "Fcl_MTH_Neutral";
    /// <summary>
    /// This blend shape causes the mouth to be smiling or relieved.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → Smiling</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthSmiling = "Fcl_MTH_Fun";
    /// <summary>
    /// This blend shape causes the mouth to be joyful or thrilled.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → Happy</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthHappy = "Fcl_MTH_Joy";
    /// <summary>
    /// This blend shape causes the mouth to be sad or unhappy.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → Sad</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthSad = "Fcl_MTH_Sorrow";
    /// <summary>
    /// This blend shape causes the mouth to be surprised or shocked.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → Surprised</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthSurprised = "Fcl_MTH_Surprised";
    /// <summary>
    /// This blend shape causes the mouth to have vampire fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Vampire Teeth (Skin)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthSkinVampireFangs = "Fcl_MTH_SkinFung";
    /// <summary>
    /// This blend shape causes the mouth to have a right vampire fang.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Vampire Tooth (Skin, Right)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthSkinVampireFangsRight = "Fcl_MTH_SkinFung_R";
    /// <summary>
    /// This blend shape causes the mouth to have a left vampire fang.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth Inside → Vampire Tooth (Skin, Left)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthSkinVampireFangsLeft = "Fcl_MTH_SkinFung_L";
    /// <summary>
    /// This blend shape causes the mouth to mouth the vowel 'A'.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → A</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthA = "Fcl_MTH_A";
    /// <summary>
    /// This blend shape causes the mouth to mouth the vowel 'I'.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → I</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthI = "Fcl_MTH_I";
    /// <summary>
    /// This blend shape causes the mouth to mouth the vowel 'U'.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → U</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthU = "Fcl_MTH_U";
    /// <summary>
    /// This blend shape causes the mouth to mouth the vowel 'E'.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → E</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthE = "Fcl_MTH_E";
    /// <summary>
    /// This blend shape causes the mouth to mouth the vowel 'O'.
    /// <br/><br/>
    /// This corresponds to the <c>Mouth (Fem/Masc) → O</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName MouthO = "Fcl_MTH_O";

    /// <summary>
    /// This blend shape causes the teeth to move backwards into the mouth, eventually clipping through.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Hide</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethHide = "Fcl_HA_Hide";
    /// <summary>
    /// This blend shape causes the teeth to have vampire fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Vampire Teeth</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethVampireFangs = "Fcl_HA_Fung1";
    /// <summary>
    /// This blend shape causes the teeth to have lower vampire fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Vampire Teeth (Lower)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethVampireFangsLower = "Fcl_HA_Fung1_Low";
    /// <summary>
    /// This blend shape causes the teeth to have upper vampire fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Vampire Teeth (Upper)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethVampireFangsUpper = "Fcl_HA_Fung1_Up";
    /// <summary>
    /// This blend shape causes the teeth to have shark fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Shark Teeth</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethSharkFangs = "Fcl_HA_Fung2";
    /// <summary>
    /// This blend shape causes the teeth to have lower shark fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Shark Teeth (Lower)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethSharkFangsLower = "Fcl_HA_Fung2_Low";
    /// <summary>
    /// This blend shape causes the teeth to have upper shark fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Shark Teeth (Upper)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethSharkFangsUpper = "Fcl_HA_Fung2_Up";
    /// <summary>
    /// This blend shape causes the teeth to have central fangs.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Front Tooth Fang</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethFrontFangs = "Fcl_HA_Fung3";
    /// <summary>
    /// This blend shape causes the teeth to have a lower central fang.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Front Tooth Fang (Lower)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethFrontFangsLower = "Fcl_HA_Fung3_Low";
    /// <summary>
    /// This blend shape causes the teeth to have an upper central fang.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Front Tooth Fang (Upper)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethFrontFangsUpper = "Fcl_HA_Fung3_Up";
    /// <summary>
    /// This blend shape causes the teeth to be shorter or shrunk.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Teeth Shrink</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethShort = "Fcl_HA_Short";
    /// <summary>
    /// This blend shape causes the lower teeth to be shorter or shrunk.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Teeth Shrink (Lower)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethShortLower = "Fcl_HA_Short_Low";
    /// <summary>
    /// This blend shape causes the upper teeth to be shorter or shrunk.
    /// <br/><br/>
    /// This corresponds to the <c>Teeth → Teeth Shrink (Upper)</c> parameter in the VRoid Studio Expression Editor.
    /// </summary>
    public static readonly StringName TeethShortUpper = "Fcl_HA_Short_Up";
}