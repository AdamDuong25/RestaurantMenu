using UnityEngine;
using TMPro;

public class ButtonsHeader : MonoBehaviour
{
  public TextMeshProUGUI headerText;

  // Sets the Text Header to the specified string.
  // If the headerText component is not assigned, this will do nothing.
  public void SetHeaderText(string text)
  {
    if (headerText != null) headerText.text = text;
  }

  // Vibecoded Section START
  // Selects the category and updates the header text accordingly.
  private void SelectCategory(string header, string category)
  {
    SetHeaderText(header);
    MenuList menuList = GetComponent<MenuList>();
    if (menuList != null) menuList.ShowCategory(category);
    else Debug.LogWarning("MenuList missing on the header button manager.", this);
  }

  // Methods for each category button click.
  public void TextKaikki() { SelectCategory("KAIKKI", null); }
  public void TextAlkuruoat() { SelectCategory("ALKURUOAT", "Alkuruoka"); }
  public void TextPaaruoat() { SelectCategory("PÄÄRUOAT", "Pääruoka"); }
  public void TextJalkiruoat() { SelectCategory("JÄLKIRUOAT", "Jälkiruoka"); }
  public void TextJuomat() { SelectCategory("JUOMAT", "Juoma"); }
  // Vibecoded Section END
}
