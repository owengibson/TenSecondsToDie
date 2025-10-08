using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TSTD
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI pickupTextField;
        [SerializeField] private InputField highscoreNameField;
        private bool textActive = false;

        TouchScreenKeyboard keyboard;

        private void DisplayPickupText(string text)
        {
            if (!textActive)
            {
                textActive = true;
                StartCoroutine(EnablePickupText(text));
            }
            else pickupTextField.text = text;
        }

        private IEnumerator EnablePickupText(string text)
        {
            pickupTextField.text = text;
            pickupTextField.CrossFadeAlpha(1f, 0.1f, true);
            yield return new WaitForSeconds(1f);
            pickupTextField.CrossFadeAlpha(0f, 0.1f, true);
            yield return new WaitForSeconds(0.1f);
            textActive = false;
        }

        public void OpenTouchScreenKeyboard()
        {
            keyboard = TouchScreenKeyboard.Open(highscoreNameField.text, TouchScreenKeyboardType.Default, false, false, false, false, "", 3);
            //Invoke("ActivateTouchScreenKeyboard", 1f);
        }

        private void ActivateTouchScreenKeyboard()
        {
            keyboard.active = true;
            Debug.Log("Is keyboard active?: " + keyboard.active);
        }

        private void OnEnable()
        {
            EventManager.OnPelletEaten += DisplayPickupText;
        }
        private void OnDisable()
        {
            EventManager.OnPelletEaten -= DisplayPickupText;
        }

    }
}