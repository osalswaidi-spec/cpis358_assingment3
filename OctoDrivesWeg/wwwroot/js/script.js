
function validateLogin() {
    var f = document.loginForm;

    if (f.email.value == "") {
        alert("Please enter your email address.");
        f.email.focus();
        return false;
    }

    if (f.pwd.value == "") {
        alert("Please enter your password.");
        f.pwd.focus();
        return false;
    }

    return true;
}

function validateSignup() {
    var f = document.signupForm;

    if (f.fname.value == "") {
        alert("First name must be filled out.");
        f.fname.focus();
        return false;
    } else if (f.lname.value == "") {
        alert("Last name must be filled out.");
        f.lname.focus();
        return false;
    } else if (f.email.value == "") {
        alert("Email address must be filled out.");
        f.email.focus();
        return false;
    } else if (f.phone.value == "") {
        alert("Phone number must be filled out.");
        f.phone.focus();
        return false;
    } else if (f.pwd.value == "") {
        alert("Please choose a password.");
        f.pwd.focus();
        return false;
    } else if (f.pwd.value != f.pwd2.value) {
        alert("The two passwords do not match.");
        f.pwd2.focus();
        return false;
    } else if (f.city.value == "") {
        alert("Please select your city.");
        f.city.focus();
        return false;
    }

    return true;
}

function checkEmpty(fieldName, msgId) {
    if (document.signupForm[fieldName].value == "") {
        document.getElementById(msgId).innerHTML =
            "This field cannot be empty.";
    } else {
        document.getElementById(msgId).innerHTML = "";
    }
}

function checkPasswords() {
    if (document.signupForm.pwd.value !=
        document.signupForm.pwd2.value) {
        document.getElementById("pwd2Msg").innerHTML =
            "The two passwords do not match.";
    } else {
        document.getElementById("pwd2Msg").innerHTML = "";
    }
}

function showPhoneHelp() {
    document.getElementById("phoneHelp").innerHTML =
        "Enter 10 digits, for example 0501234567";
}

function hidePhoneHelp() {
    document.getElementById("phoneHelp").innerHTML = "";
}

function formCleared() {
    alert("The form was cleared.");
}
